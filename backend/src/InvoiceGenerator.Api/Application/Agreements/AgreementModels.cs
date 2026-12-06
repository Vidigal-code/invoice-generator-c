using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using InvoiceGenerator.Api.Application.Billets;
using InvoiceGenerator.Api.Application.Debt;
using InvoiceGenerator.Api.Domain.Agreements;
using InvoiceGenerator.Api.Domain.Entities;
using InvoiceGenerator.Api.Domain.Enums;
using InvoiceGenerator.Api.Domain.Wallets;

namespace InvoiceGenerator.Api.Application.Agreements;

/// <summary>Condições escolhidas para o acordo. Os valores são sempre apurados pelo servidor.</summary>
/// <param name="ContractId">Contrato a negociar.</param>
/// <param name="InstallmentsCount">Quantidade de parcelas do acordo.</param>
/// <param name="FirstDueDate">Vencimento da primeira parcela; as demais vencem mensalmente.</param>
/// <param name="ExpectedTotalAmount">
/// Total exibido na simulação. Se informado e diferente do total reapurado, a formalização é recusada (HTTP 409).
/// </param>
public sealed record AgreementRequest(
    [property: JsonRequired] Guid ContractId,
    [property: JsonRequired][Range(1, 120)] int InstallmentsCount,
    [property: JsonRequired] DateOnly FirstDueDate,
    decimal? ExpectedTotalAmount = null);

public sealed record PlannedInstallmentResponse(int Number, DateOnly DueDate, decimal Amount);

public sealed record AgreementSimulationResponse(
    Guid ContractId,
    DateOnly ReferenceDate,
    decimal PrincipalAmount,
    decimal PenaltyAmount,
    decimal InterestAmount,
    decimal ChargesDiscountPercent,
    decimal DiscountAmount,
    decimal TotalAmount,
    IReadOnlyList<PlannedInstallmentResponse> Installments)
{
    public static AgreementSimulationResponse From(ContractDebt source, AgreementPlan plan) => new(
        source.Contract.Id,
        source.Debt.ReferenceDate,
        source.Debt.PrincipalAmount,
        source.Debt.PenaltyAmount,
        source.Debt.InterestAmount,
        plan.ChargesDiscountPercent,
        plan.DiscountAmount,
        plan.TotalAmount,
        [.. plan.Installments.Select(i => new PlannedInstallmentResponse(i.Number, i.DueDate, i.Amount))]);
}

public sealed record AgreementSummaryResponse(
    Guid Id,
    Guid ContractId,
    string ContractNumber,
    string DebtorName,
    AgreementStatus Status,
    DateTime CreatedAt,
    decimal TotalAmount,
    int InstallmentsCount);

public sealed record AgreementItemResponse(
    int InstallmentNumber,
    DateOnly DueDate,
    decimal Principal,
    int DaysOverdue,
    decimal Penalty,
    decimal Interest,
    decimal Total);

public sealed record AgreementResponse(
    Guid Id,
    Guid ContractId,
    string ContractNumber,
    string DebtorName,
    string DebtorDocument,
    AgreementStatus Status,
    DateTime CreatedAt,
    DateOnly ReferenceDate,
    string RulesVersion,
    decimal PenaltyPercent,
    decimal MonthlyInterestPercent,
    decimal ChargesDiscountPercent,
    decimal PrincipalAmount,
    decimal PenaltyAmount,
    decimal InterestAmount,
    decimal DiscountAmount,
    decimal TotalAmount,
    IReadOnlyList<AgreementItemResponse> Items,
    IReadOnlyList<BilletResponse> Billets)
{
    public static AgreementResponse From(Agreement agreement, string contractNumber, BilletIssuer issuer) => new(
        agreement.Id,
        agreement.ContractId,
        contractNumber,
        agreement.DebtorName,
        agreement.DebtorDocument,
        agreement.Status,
        agreement.CreatedAt,
        agreement.ReferenceDate,
        agreement.RulesVersion,
        agreement.PenaltyPercent,
        agreement.MonthlyInterestPercent,
        agreement.ChargesDiscountPercent,
        agreement.PrincipalAmount,
        agreement.PenaltyAmount,
        agreement.InterestAmount,
        agreement.DiscountAmount,
        agreement.TotalAmount,
        [.. agreement.Items
            .OrderBy(item => item.InstallmentNumber)
            .Select(item => new AgreementItemResponse(
                item.InstallmentNumber,
                item.DueDate,
                item.Principal,
                item.DaysOverdue,
                item.Penalty,
                item.Interest,
                item.Total))],
        [.. agreement.Billets.OrderBy(billet => billet.Number).Select(billet => BilletResponse.From(billet, issuer))]);
}
