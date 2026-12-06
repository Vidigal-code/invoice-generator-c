using System.Text.Json;
using InvoiceGenerator.Api.Application.Common;
using InvoiceGenerator.Api.Domain.Entities;
using InvoiceGenerator.Api.Infrastructure.Persistence;
using InvoiceGenerator.Api.Infrastructure.Time;

namespace InvoiceGenerator.Api.Application.Audit;

public static class AuditActions
{
    public const string LoginSucceeded = "LoginSucceeded";
    public const string LoginFailed = "LoginFailed";
    public const string UserRegistered = "UserRegistered";
    public const string UserUpdated = "UserUpdated";
    public const string PasswordReset = "PasswordReset";
    public const string ContractCreated = "ContractCreated";
    public const string ContractUpdated = "ContractUpdated";
    public const string ContractCancelled = "ContractCancelled";
    public const string AgreementFormalized = "AgreementFormalized";
}

/// <summary>
/// Acrescenta registros de auditoria à unidade de trabalho corrente:
/// são gravados na mesma transação da alteração de negócio que descrevem.
/// </summary>
public sealed class AuditTrail(AppDbContext db, ICurrentUser currentUser, BusinessClock clock)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public void Record(string action, string entityName, string? entityId, object? details = null, Guid? userId = null) =>
        db.AuditLogs.Add(new AuditLog
        {
            OccurredAt = clock.UtcNow,
            UserId = userId ?? currentUser.Id,
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            Details = details is null ? null : JsonSerializer.Serialize(details, JsonOptions),
            IpAddress = currentUser.IpAddress
        });
}
