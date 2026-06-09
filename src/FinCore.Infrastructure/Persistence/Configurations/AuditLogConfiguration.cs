using FinCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinCore.Infrastructure.Persistence.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("audit_logs");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.PerformedBy)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(a => a.PreviousStatus)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(a => a.NewStatus)
            .HasConversion<int>()
            .IsRequired();

        builder.HasIndex(a => a.TransactionId);
        builder.HasIndex(a => a.Timestamp);

        builder.HasOne(a => a.Transaction)
            .WithMany(t => t.AuditLogs)
            .HasForeignKey(a => a.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
