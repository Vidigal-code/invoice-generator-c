using InvoiceGenerator.Api.Domain.Debt;
using InvoiceGenerator.Api.Domain.Entities;
using InvoiceGenerator.Api.Domain.Enums;
using InvoiceGenerator.Api.Domain.Wallets;

namespace InvoiceGenerator.Api.Application.Debt;

/// <summary>Contrato, regras da carteira e dívida apurada na data de referência.</summary>
public sealed record ContractDebt(Contract Contract, WalletRules Rules, DebtCalculation Debt);

/// <summary>Dívida atualizada com a memória de cálculo e as condições de negociação da carteira.</summary>
public sealed record DebtResponse(
    Guid ContractId,
    string ContractNumber,
    string DebtorName,
    WalletPortfolio Portfolio,
    ContractStatus ContractStatus,
    DateOnly ReferenceDate,
    string RulesVersion,
    decimal PenaltyPercent,
    decimal MonthlyInterestPercent,
    decimal PrincipalAmount,
    decimal PenaltyAmount,
    decimal InterestAmount,
    decimal TotalAmount,
    IReadOnlyList<InstallmentDebtResponse> Installments,
    NegotiationTermsResponse Terms)
{
    public static DebtResponse From(ContractDebt source)
    {
        var (contract, rules, debt) = source;
        return new DebtResponse(
            contract.Id,
            contract.ContractNumber,
            contract.DebtorName,
            contract.Portfolio,
            contract.Status,
            debt.ReferenceDate,
            rules.RulesVersion,
            rules.PenaltyPercent,
            rules.MonthlyInterestPercent,
            debt.PrincipalAmount,
            debt.PenaltyAmount,
            debt.InterestAmount,
            debt.TotalAmount,
            [.. debt.Installments.Select(InstallmentDebtResponse.From)],
            NegotiationTermsResponse.From(rules, debt.ReferenceDate));
    }
}

public sealed record InstallmentDebtResponse(
    Guid InstallmentId,
    int Number,
    DateOnly DueDate,
    decimal Principal,
    int DaysOverdue,
    decimal Penalty,
    decimal Interest,
    decimal Total)
{
    public static InstallmentDebtResponse From(InstallmentDebt item) => new(
        item.InstallmentId,
        item.Number,
        item.DueDate,
        item.Principal,
        item.DaysOverdue,
        item.Penalty,
        item.Interest,
        item.Total);
}

public sealed record NegotiationTermsResponse(
    int MaxInstallments,
    decimal MinInstallmentAmount,
    DateOnly MinFirstDueDate,
    DateOnly MaxFirstDueDate,
    IReadOnlyList<DiscountTierResponse> DiscountTiers)
{
    public static NegotiationTermsResponse From(WalletRules rules, DateOnly today) => new(
        rules.MaxInstallments,
        rules.MinInstallmentAmount,
        today,
        today.AddDays(rules.MaxDaysToFirstDueDate),
        [.. rules.DiscountTiers.Select(tier => new DiscountTierResponse(tier.MaxInstallments, tier.ChargesDiscountPercent))]);
}

public sealed record DiscountTierResponse(int MaxInstallments, decimal ChargesDiscountPercent);
