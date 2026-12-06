using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using InvoiceGenerator.Api.Application.Audit;
using InvoiceGenerator.Api.Application.Auth;
using InvoiceGenerator.Api.Application.Common;
using InvoiceGenerator.Api.Domain.Common;
using InvoiceGenerator.Api.Domain.Entities;
using InvoiceGenerator.Api.Domain.Enums;
using InvoiceGenerator.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace InvoiceGenerator.Api.Application.Admin;

public sealed record UserResponse(Guid Id, string Username, string Email, UserRole Role, bool IsActive, DateTime CreatedAt);

public sealed record UpdateUserRequest(
    [Required, StringLength(50, MinimumLength = 3), RegularExpression(@"^[a-zA-Z0-9._-]+$")] string Username,
    [Required, EmailAddress, StringLength(254)] string Email,
    [property: JsonRequired][EnumDataType(typeof(UserRole))] UserRole Role,
    [property: JsonRequired] bool IsActive);

public sealed record ResetPasswordRequest([Required, StrongPassword] string NewPassword);

public sealed class UserAdminService(
    AppDbContext db,
    ICurrentUser currentUser,
    IPasswordHasher<User> passwordHasher,
    AuditTrail audit)
{
    private const string UserEntity = nameof(User);

    public Task<PagedResponse<UserResponse>> ListAsync(string? search, PageRequest page, CancellationToken cancellationToken)
    {
        var users = db.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = AuthService.Normalize(search);
            users = users.Where(u => u.Username.Contains(term) || u.Email.Contains(term));
        }

        return users
            .OrderBy(u => u.Username)
            .Select(u => new UserResponse(u.Id, u.Username, u.Email, u.Role, u.IsActive, u.CreatedAt))
            .ToPagedAsync(page, cancellationToken);
    }

    public async Task UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await FindAsync(id, cancellationToken);
        var username = AuthService.Normalize(request.Username);
        var email = AuthService.Normalize(request.Email);

        if (id == currentUser.Id && (!request.IsActive || request.Role != UserRole.Admin))
        {
            throw new DomainRuleException("Não é possível desativar ou rebaixar o próprio usuário.");
        }

        if (await db.Users.AnyAsync(u => u.Id != id && (u.Username == username || u.Email == email), cancellationToken))
        {
            throw new ConflictException("Nome de usuário ou e-mail já cadastrado.");
        }

        var previous = new { user.Username, user.Email, user.Role, user.IsActive };
        user.Username = username;
        user.Email = email;
        user.Role = request.Role;
        user.IsActive = request.IsActive;

        var current = new { user.Username, user.Email, user.Role, user.IsActive };
        audit.Record(AuditActions.UserUpdated, UserEntity, id.ToString(), new { previous, current });
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task ResetPasswordAsync(Guid id, ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        var user = await FindAsync(id, cancellationToken);
        user.PasswordHash = passwordHasher.HashPassword(user, request.NewPassword);
        audit.Record(AuditActions.PasswordReset, UserEntity, id.ToString());
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task<User> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await db.Users.SingleOrDefaultAsync(u => u.Id == id, cancellationToken)
        ?? throw new NotFoundException("Usuário não encontrado.");
}
