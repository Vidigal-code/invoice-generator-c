using System.Security.Claims;
using InvoiceGenerator.Api.Domain.Entities;
using InvoiceGenerator.Api.Domain.Enums;
using InvoiceGenerator.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

namespace InvoiceGenerator.Api.Api.Security;

/// <summary>
/// Sessão por cookie para a API: responde 401/403 em vez de redirecionar e revalida o usuário
/// a cada requisição, para que desativação ou troca de perfil tenham efeito imediato.
/// </summary>
public sealed class SessionCookieEvents(AppDbContext db) : CookieAuthenticationEvents
{
    public static ClaimsPrincipal CreatePrincipal(User user) => new(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        ],
        CookieAuthenticationDefaults.AuthenticationScheme));

    public override Task RedirectToLogin(RedirectContext<CookieAuthenticationOptions> context)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    }

    public override Task RedirectToAccessDenied(RedirectContext<CookieAuthenticationOptions> context)
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    }

    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        var principal = context.Principal;
        var isCurrent = Guid.TryParse(principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)
            && Enum.TryParse<UserRole>(principal?.FindFirstValue(ClaimTypes.Role), out var role)
            && await db.Users.AsNoTracking().AnyAsync(
                u => u.Id == userId && u.IsActive && u.Role == role,
                context.HttpContext.RequestAborted);

        if (!isCurrent)
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}
