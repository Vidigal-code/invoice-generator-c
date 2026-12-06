using InvoiceGenerator.Api.Domain.Common;
using InvoiceGenerator.Api.Domain.Entities;
using InvoiceGenerator.Api.Domain.Enums;
using InvoiceGenerator.Api.Domain.Wallets;

namespace InvoiceGenerator.Api.Domain.Debt;

/// <summary>
/// Apura o saldo devedor atualizado das parcelas em aberto.
/// Por parcela: multa = principal × multa%; juros = principal × (juros% a.m. ÷ 30) × dias de atraso.
/// Cada componente é arredondado ao centavo, de modo que os totais são a soma exata das parcelas.
/// </summary>
public static class DebtCalculator
{
    private const int CommercialMonthDays = 30;

    public static DebtCalculation Calculate(IEnumerable<Installment> installments, WalletRules rules, DateOnly referenceDate)
    {
        var items = installments
            .Where(installment => installment.Status == InstallmentStatus.Open)
            .OrderBy(installment => installment.Number)
            .Select(installment => Update(installment, rules, referenceDate))
            .ToList();

        return new DebtCalculation(referenceDate, items);
    }

    private static InstallmentDebt Update(Installment installment, WalletRules rules, DateOnly referenceDate)
    {
        var daysOverdue = Math.Max(0, referenceDate.DayNumber - installment.DueDate.DayNumber);
        var penalty = daysOverdue > 0 ? Money.PercentOf(installment.Amount, rules.PenaltyPercent) : 0m;
        var interest = Money.Round(
            installment.Amount * rules.MonthlyInterestPercent / 100m / CommercialMonthDays * daysOverdue);

        return new InstallmentDebt(
            installment.Id,
            installment.Number,
            installment.DueDate,
            installment.Amount,
            daysOverdue,
            penalty,
            interest);
    }
}
