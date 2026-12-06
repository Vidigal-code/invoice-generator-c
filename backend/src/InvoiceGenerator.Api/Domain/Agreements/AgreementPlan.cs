namespace InvoiceGenerator.Api.Domain.Agreements;

/// <summary>Condições de negociação apuradas para um acordo.</summary>
public sealed record AgreementPlan(
    decimal ChargesDiscountPercent,
    decimal DiscountAmount,
    decimal TotalAmount,
    IReadOnlyList<PlannedInstallment> Installments);

public sealed record PlannedInstallment(int Number, DateOnly DueDate, decimal Amount);
