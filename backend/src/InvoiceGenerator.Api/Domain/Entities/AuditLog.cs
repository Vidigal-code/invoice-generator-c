namespace InvoiceGenerator.Api.Domain.Entities;

/// <summary>Registro imutável de uma ação de negócio (quem, quando, o quê).</summary>
public sealed class AuditLog
{
    public long Id { get; init; }

    public DateTime OccurredAt { get; init; }

    public Guid? UserId { get; init; }

    public required string Action { get; init; }

    public required string EntityName { get; init; }

    public string? EntityId { get; init; }

    public string? Details { get; init; }

    public string? IpAddress { get; init; }
}
