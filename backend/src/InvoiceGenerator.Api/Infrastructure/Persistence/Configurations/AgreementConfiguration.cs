using InvoiceGenerator.Api.Domain.Entities;
using InvoiceGenerator.Api.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvoiceGenerator.Api.Infrastructure.Persistence.Configurations;

internal sealed class AgreementConfiguration : IEntityTypeConfiguration<Agreement>
{
    public void Configure(EntityTypeBuilder<Agreement> builder)
    {
        builder.Property(a => a.DebtorName).HasMaxLength(200);
        builder.Property(a => a.DebtorDocument).HasMaxLength(14);
        builder.Property(a => a.RulesVersion).HasMaxLength(20);
        builder.Property(a => a.PenaltyPercent).HasPrecision(7, 4);
        builder.Property(a => a.MonthlyInterestPercent).HasPrecision(7, 4);
        builder.Property(a => a.ChargesDiscountPercent).HasPrecision(7, 4);

        builder.HasOne(a => a.Contract)
            .WithMany(c => c.Agreements)
            .HasForeignKey(a => a.ContractId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(a => a.Items)
            .WithOne()
            .HasForeignKey(i => i.AgreementId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(a => a.Billets)
            .WithOne(b => b.Agreement)
            .HasForeignKey(b => b.AgreementId)
            .OnDelete(DeleteBehavior.Cascade);

        // Garante, no banco, um único acordo ativo por contrato mesmo sob concorrência.
        builder.HasIndex(a => a.ContractId)
            .IsUnique()
            .HasFilter($"[Status] = '{nameof(AgreementStatus.Active)}'");
    }
}

internal sealed class AgreementItemConfiguration : IEntityTypeConfiguration<AgreementItem>
{
    public void Configure(EntityTypeBuilder<AgreementItem> builder) => builder.Ignore(i => i.Total);
}

internal sealed class BilletConfiguration : IEntityTypeConfiguration<Billet>
{
    public void Configure(EntityTypeBuilder<Billet> builder) =>
        builder.HasIndex(b => new { b.AgreementId, b.Number }).IsUnique();
}
