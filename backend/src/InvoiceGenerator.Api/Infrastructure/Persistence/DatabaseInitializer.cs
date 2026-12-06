using System.ComponentModel.DataAnnotations;
using InvoiceGenerator.Api.Domain.Entities;
using InvoiceGenerator.Api.Domain.Enums;
using InvoiceGenerator.Api.Infrastructure.Time;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace InvoiceGenerator.Api.Infrastructure.Persistence;

public sealed class DatabaseOptions
{
    public const string SectionName = "Database";

    /// <summary>Aplica as migrations pendentes na subida (desenvolvimento e demonstração).</summary>
    public bool ApplyMigrationsOnStartup { get; init; }

    /// <summary>Cria contratos de demonstração da carteira quando não existe nenhum contrato.</summary>
    public bool SeedDemoData { get; init; }
}

/// <summary>Administrador inicial, criado apenas quando as três propriedades estão configuradas.</summary>
public sealed class AdminSeedOptions
{
    public const string SectionName = "Seed:Admin";

    [StringLength(50)]
    public string Username { get; init; } = string.Empty;

    [StringLength(254)]
    public string Email { get; init; } = string.Empty;

    public string Password { get; init; } = string.Empty;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Email) && !string.IsNullOrWhiteSpace(Password);
}

public sealed partial class DatabaseInitializer(
    AppDbContext db,
    IOptions<DatabaseOptions> databaseOptions,
    IOptions<AdminSeedOptions> adminOptions,
    IPasswordHasher<User> passwordHasher,
    BusinessClock clock,
    ILogger<DatabaseInitializer> logger)
{
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        if (databaseOptions.Value.ApplyMigrationsOnStartup)
        {
            await db.Database.MigrateAsync(cancellationToken);
        }

        await SeedAdminAsync(cancellationToken);

        if (databaseOptions.Value.SeedDemoData && !await db.Contracts.AnyAsync(cancellationToken))
        {
            db.Contracts.AddRange(DemoData.Contracts(clock.Today, clock.UtcNow));
            await db.SaveChangesAsync(cancellationToken);
            LogDemoDataSeeded(logger);
        }
    }

    private async Task SeedAdminAsync(CancellationToken cancellationToken)
    {
        var admin = adminOptions.Value;
        if (!admin.IsConfigured || await db.Users.AnyAsync(u => u.Role == UserRole.Admin, cancellationToken))
        {
            return;
        }

        var user = new User
        {
            Username = admin.Username.Trim().ToLowerInvariant(),
            Email = admin.Email.Trim().ToLowerInvariant(),
            Role = UserRole.Admin,
            CreatedAt = clock.UtcNow
        };
        user.PasswordHash = passwordHasher.HashPassword(user, admin.Password);

        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);
        LogAdminSeeded(logger, user.Username);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Usuário administrador inicial '{Username}' criado.")]
    private static partial void LogAdminSeeded(ILogger logger, string username);

    [LoggerMessage(Level = LogLevel.Information, Message = "Contratos de demonstração criados.")]
    private static partial void LogDemoDataSeeded(ILogger logger);
}
