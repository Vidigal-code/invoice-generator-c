using InvoiceGenerator.Api.Api.Security;
using InvoiceGenerator.Api.Application.Auth;
using InvoiceGenerator.Api.Application.Common;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace InvoiceGenerator.Api.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(AuthService auth, ICurrentUser currentUser) : ControllerBase
{
    /// <summary>Autentica por e-mail ou nome de usuário e abre a sessão (cookie HttpOnly).</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingOptions.AuthPolicy)]
    [ProducesResponseType<SessionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<SessionResponse> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await auth.LoginAsync(request, cancellationToken);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            SessionCookieEvents.CreatePrincipal(user));
        return SessionResponse.From(user);
    }

    /// <summary>Cadastra um usuário do portal (perfil User).</summary>
    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingOptions.AuthPolicy)]
    [ProducesResponseType<SessionResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var user = await auth.RegisterAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Me), SessionResponse.From(user));
    }

    /// <summary>Encerra a sessão atual.</summary>
    [HttpPost("logout")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }

    /// <summary>Devolve o usuário da sessão atual.</summary>
    [HttpGet("me")]
    public async Task<SessionResponse> Me(CancellationToken cancellationToken) =>
        SessionResponse.From(await auth.GetAsync(currentUser.Id ?? Guid.Empty, cancellationToken));
}
