using InvoiceGenerator.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvoiceGenerator.Api.Infrastructure.Persistence.Configurations;

internal sealed class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.Property(l => l.Action).HasMaxLength(60);
        builder.Property(l => l.EntityName).HasMaxLength(60);
        builder.Property(l => l.EntityId).HasMaxLength(60);
        builder.Property(l => l.IpAddress).HasMaxLength(45);
        builder.HasIndex(l => new { l.EntityName, l.EntityId });
        builder.HasIndex(l => l.OccurredAt);
    }
}
