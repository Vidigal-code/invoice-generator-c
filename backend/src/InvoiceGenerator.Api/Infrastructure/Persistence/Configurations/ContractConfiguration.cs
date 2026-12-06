using InvoiceGenerator.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvoiceGenerator.Api.Infrastructure.Persistence.Configurations;

internal sealed class ContractConfiguration : IEntityTypeConfiguration<Contract>
{
    public void Configure(EntityTypeBuilder<Contract> builder)
    {
        builder.Property(c => c.ContractNumber).HasMaxLength(50);
        builder.Property(c => c.DebtorName).HasMaxLength(200);
        builder.Property(c => c.DebtorDocument).HasMaxLength(14);
        builder.HasIndex(c => c.ContractNumber).IsUnique();
        builder.HasIndex(c => c.DebtorDocument);

        builder.HasOne(c => c.OwnerUser)
            .WithMany()
            .HasForeignKey(c => c.OwnerUserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(c => c.Installments)
            .WithOne()
            .HasForeignKey(i => i.ContractId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class InstallmentConfiguration : IEntityTypeConfiguration<Installment>
{
    public void Configure(EntityTypeBuilder<Installment> builder) =>
        builder.HasIndex(i => new { i.ContractId, i.Number }).IsUnique();
}
