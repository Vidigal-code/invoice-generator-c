using InvoiceGenerator.Api.Api.Security;
using InvoiceGenerator.Api.Application.Admin;
using InvoiceGenerator.Api.Application.Audit;
using InvoiceGenerator.Api.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceGenerator.Api.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Policy = Policies.Admin)]
public sealed class AdminController(UserAdminService users, AuditLogService auditLogs) : ControllerBase
{
    [HttpGet("users")]
    public Task<PagedResponse<UserResponse>> ListUsers(
        [FromQuery] string? search,
        [FromQuery] PageRequest page,
        CancellationToken cancellationToken) =>
        users.ListAsync(search, page, cancellationToken);

    [HttpPut("users/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateUser(Guid id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        await users.UpdateAsync(id, request, cancellationToken);
        return NoContent();
    }

    [HttpPost("users/{id:guid}/reset-password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ResetPassword(Guid id, ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        await users.ResetPasswordAsync(id, request, cancellationToken);
        return NoContent();
    }

    /// <summary>Trilha de auditoria: logins, cadastros, contratos e acordos.</summary>
    [HttpGet("audit-logs")]
    public Task<PagedResponse<AuditLogResponse>> ListAuditLogs(
        [FromQuery] AuditLogFilter filter,
        [FromQuery] PageRequest page,
        CancellationToken cancellationToken) =>
        auditLogs.ListAsync(filter, page, cancellationToken);
}
