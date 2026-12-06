using System.Security.Claims;
using InvoiceGenerator.Api.Application.Common;
using InvoiceGenerator.Api.Domain.Enums;

namespace InvoiceGenerator.Api.Api.Security;

public sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public Guid? Id =>
        Guid.TryParse(Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    public bool IsAdmin => Principal?.IsInRole(nameof(UserRole.Admin)) == true;

    public string? IpAddress => accessor.HttpContext?.Connection.RemoteIpAddress?.ToString();
}
