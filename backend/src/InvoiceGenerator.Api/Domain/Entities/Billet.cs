using InvoiceGenerator.Api.Domain.Agreements;
using InvoiceGenerator.Api.Domain.Enums;

namespace InvoiceGenerator.Api.Domain.Entities;

/// <summary>Boleto de uma parcela do acordo. O identificador sequencial é o "nosso número".</summary>
public sealed class Billet
{
    private Billet()
    {
    }

    public long Id { get; private init; }

    public Guid AgreementId { get; private init; }

    public Agreement? Agreement { get; private init; }

    public int Number { get; private init; }

    public DateOnly DueDate { get; private init; }

    public decimal Amount { get; private init; }

    public BilletStatus Status { get; private set; } = BilletStatus.Pending;

    public static Billet From(PlannedInstallment installment) => new()
    {
        Number = installment.Number,
        DueDate = installment.DueDate,
        Amount = installment.Amount
    };

    public void Cancel() => Status = BilletStatus.Cancelled;
}
