using InvoiceGenerator.Api.Application.Common;
using InvoiceGenerator.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InvoiceGenerator.Api.Application.Audit;

public sealed record AuditLogResponse(
    long Id,
    DateTime OccurredAt,
    Guid? UserId,
    string? Username,
    string Action,
    string EntityName,
    string? EntityId,
    string? Details,
    string? IpAddress);

public sealed record AuditLogFilter
{
    public string? EntityName { get; init; }

    public string? EntityId { get; init; }

    public string? Action { get; init; }
}

public sealed class AuditLogService(AppDbContext db)
{
    public Task<PagedResponse<AuditLogResponse>> ListAsync(
        AuditLogFilter filter,
        PageRequest page,
        CancellationToken cancellationToken)
    {
        var logs = db.AuditLogs.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.EntityName))
        {
            logs = logs.Where(log => log.EntityName == filter.EntityName);
        }

        if (!string.IsNullOrWhiteSpace(filter.EntityId))
        {
            logs = logs.Where(log => log.EntityId == filter.EntityId);
        }

        if (!string.IsNullOrWhiteSpace(filter.Action))
        {
            logs = logs.Where(log => log.Action == filter.Action);
        }

        var query =
            from log in logs
            join user in db.Users.AsNoTracking() on log.UserId equals (Guid?)user.Id into users
            from user in users.DefaultIfEmpty()
            orderby log.Id descending
            select new AuditLogResponse(
                log.Id,
                log.OccurredAt,
                log.UserId,
                user == null ? null : user.Username,
                log.Action,
                log.EntityName,
                log.EntityId,
                log.Details,
                log.IpAddress);

        return query.ToPagedAsync(page, cancellationToken);
    }
}
