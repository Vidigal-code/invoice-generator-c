using InvoiceGenerator.Api.Domain.Entities;
using InvoiceGenerator.Api.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace InvoiceGenerator.Api.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    private const int EnumMaxLength = 32;

    public DbSet<User> Users => Set<User>();

    public DbSet<Contract> Contracts => Set<Contract>();

    public DbSet<Installment> Installments => Set<Installment>();

    public DbSet<Agreement> Agreements => Set<Agreement>();

    public DbSet<Billet> Billets => Set<Billet>();

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<WalletPortfolio>().HaveConversion<string>().HaveMaxLength(EnumMaxLength);
        configurationBuilder.Properties<ContractStatus>().HaveConversion<string>().HaveMaxLength(EnumMaxLength);
        configurationBuilder.Properties<InstallmentStatus>().HaveConversion<string>().HaveMaxLength(EnumMaxLength);
        configurationBuilder.Properties<AgreementStatus>().HaveConversion<string>().HaveMaxLength(EnumMaxLength);
        configurationBuilder.Properties<BilletStatus>().HaveConversion<string>().HaveMaxLength(EnumMaxLength);
        configurationBuilder.Properties<UserRole>().HaveConversion<string>().HaveMaxLength(EnumMaxLength);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}
