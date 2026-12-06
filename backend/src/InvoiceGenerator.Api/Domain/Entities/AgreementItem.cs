using InvoiceGenerator.Api.Domain.Debt;

namespace InvoiceGenerator.Api.Domain.Entities;

/// <summary>Memória de cálculo de uma parcela original incluída no acordo.</summary>
public sealed class AgreementItem
{
    private AgreementItem()
    {
    }

    public Guid Id { get; private init; } = Guid.CreateVersion7();

    public Guid AgreementId { get; private init; }

    public Guid InstallmentId { get; private init; }

    public int InstallmentNumber { get; private init; }

    public DateOnly DueDate { get; private init; }

    public decimal Principal { get; private init; }

    public int DaysOverdue { get; private init; }

    public decimal Penalty { get; private init; }

    public decimal Interest { get; private init; }

    public decimal Total => Principal + Penalty + Interest;

    public static AgreementItem From(InstallmentDebt debt) => new()
    {
        InstallmentId = debt.InstallmentId,
        InstallmentNumber = debt.Number,
        DueDate = debt.DueDate,
        Principal = debt.Principal,
        DaysOverdue = debt.DaysOverdue,
        Penalty = debt.Penalty,
        Interest = debt.Interest
    };
}
