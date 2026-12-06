using System.ComponentModel.DataAnnotations;
using InvoiceGenerator.Api.Application.Audit;
using InvoiceGenerator.Api.Application.Common;
using InvoiceGenerator.Api.Domain.Entities;
using InvoiceGenerator.Api.Domain.Enums;
using InvoiceGenerator.Api.Infrastructure.Persistence;
using InvoiceGenerator.Api.Infrastructure.Time;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace InvoiceGenerator.Api.Application.Auth;

public sealed record LoginRequest(
    [Required, StringLength(254)] string Email,
    [Required, StringLength(128)] string Password);

public sealed record RegisterRequest(
    [Required, StringLength(50, MinimumLength = 3), RegularExpression(@"^[a-zA-Z0-9._-]+$")] string Username,
    [Required, EmailAddress, StringLength(254)] string Email,
    [Required, StrongPassword] string Password);

public sealed record SessionResponse(Guid Id, string Username, string Email, UserRole Role)
{
    public static SessionResponse From(User user) => new(user.Id, user.Username, user.Email, user.Role);
}

/// <summary>Credenciais inválidas ou usuário inativo (HTTP 401).</summary>
public sealed class InvalidCredentialsException() : Exception("Credenciais inválidas.");

public sealed class AuthService(
    AppDbContext db,
    IPasswordHasher<User> passwordHasher,
    AuditTrail audit,
    BusinessClock clock)
{
    private const string UserEntity = nameof(User);

    /// <summary>Valida as credenciais (e-mail ou nome de usuário) e devolve o usuário autenticado.</summary>
    public async Task<User> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var login = Normalize(request.Email);
        var user = await db.Users.SingleOrDefaultAsync(u => u.Email == login || u.Username == login, cancellationToken);

        if (user is null || !user.IsActive || !PasswordMatches(user, request.Password))
        {
            audit.Record(AuditActions.LoginFailed, UserEntity, user?.Id.ToString(), userId: user?.Id);
            await db.SaveChangesAsync(cancellationToken);
            throw new InvalidCredentialsException();
        }

        audit.Record(AuditActions.LoginSucceeded, UserEntity, user.Id.ToString(), userId: user.Id);
        await db.SaveChangesAsync(cancellationToken);
        return user;
    }

    public async Task<User> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var username = Normalize(request.Username);
        var email = Normalize(request.Email);

        if (await db.Users.AnyAsync(u => u.Username == username || u.Email == email, cancellationToken))
        {
            throw new ConflictException("Nome de usuário ou e-mail já cadastrado.");
        }

        var user = new User { Username = username, Email = email, CreatedAt = clock.UtcNow };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        db.Users.Add(user);
        audit.Record(AuditActions.UserRegistered, UserEntity, user.Id.ToString(), userId: user.Id);
        await db.SaveChangesAsync(cancellationToken);
        return user;
    }

    public async Task<User> GetAsync(Guid userId, CancellationToken cancellationToken) =>
        await db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == userId && u.IsActive, cancellationToken)
        ?? throw new InvalidCredentialsException();

    internal static string Normalize(string value) => value.Trim().ToLowerInvariant();

    private bool PasswordMatches(User user, string password)
    {
        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = passwordHasher.HashPassword(user, password);
        }

        return result != PasswordVerificationResult.Failed;
    }
}
