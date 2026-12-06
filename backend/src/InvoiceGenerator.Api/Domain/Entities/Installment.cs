using InvoiceGenerator.Api.Domain.Enums;

namespace InvoiceGenerator.Api.Domain.Entities;

/// <summary>Parcela original do contrato.</summary>
public sealed class Installment
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public Guid ContractId { get; init; }

    public int Number { get; init; }

    public DateOnly DueDate { get; init; }

    public decimal Amount { get; init; }

    public InstallmentStatus Status { get; private set; } = InstallmentStatus.Open;

    public void MarkRenegotiated() => Status = InstallmentStatus.Renegotiated;
}
