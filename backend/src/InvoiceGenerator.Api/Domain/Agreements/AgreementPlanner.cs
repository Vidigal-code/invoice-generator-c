using System.Globalization;
using InvoiceGenerator.Api.Domain.Common;
using InvoiceGenerator.Api.Domain.Debt;
using InvoiceGenerator.Api.Domain.Wallets;

namespace InvoiceGenerator.Api.Domain.Agreements;

/// <summary>
/// Define as condições de um acordo a partir da dívida apurada e das regras da carteira:
/// desconto sobre encargos conforme a quantidade de parcelas, valor e vencimento de cada parcela.
/// </summary>
public static class AgreementPlanner
{
    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

    public static AgreementPlan Plan(
        DebtCalculation debt,
        WalletRules rules,
        int installmentsCount,
        DateOnly firstDueDate,
        DateOnly today)
    {
        if (debt.Installments.Count == 0)
        {
            throw new DomainRuleException("O contrato não possui parcelas em aberto para negociar.");
        }

        if (installmentsCount < 1 || installmentsCount > rules.MaxInstallments)
        {
            throw new DomainRuleException(
                $"A quantidade de parcelas deve estar entre 1 e {rules.MaxInstallments}.");
        }

        var lastAllowedDueDate = today.AddDays(rules.MaxDaysToFirstDueDate);
        if (firstDueDate < today || firstDueDate > lastAllowedDueDate)
        {
            throw new DomainRuleException(
                $"O primeiro vencimento deve estar entre {today:dd/MM/yyyy} e {lastAllowedDueDate:dd/MM/yyyy}.");
        }

        var discountPercent = rules.ChargesDiscountPercentFor(installmentsCount);
        var discount = Money.PercentOf(debt.ChargesAmount, discountPercent);
        var total = debt.TotalAmount - discount;

        var amounts = Money.Split(total, installmentsCount);
        if (installmentsCount > 1 && amounts[^1] < rules.MinInstallmentAmount)
        {
            throw new DomainRuleException(
                $"O valor de cada parcela deve ser de no mínimo {rules.MinInstallmentAmount.ToString("C", PtBr)}.");
        }

        var installments = amounts
            .Select((amount, index) => new PlannedInstallment(index + 1, firstDueDate.AddMonths(index), amount))
            .ToList();

        return new AgreementPlan(discountPercent, discount, total, installments);
    }
}
