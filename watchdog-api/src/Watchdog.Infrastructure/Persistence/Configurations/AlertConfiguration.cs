using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Watchdog.Domain.Entities;

namespace Watchdog.Infrastructure.Persistence.Configurations;

public sealed class AlertConfiguration : IEntityTypeConfiguration<Alert>
{
    public void Configure(EntityTypeBuilder<Alert> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
               .ValueGeneratedOnAdd();

        builder.Property(a => a.ClientId)
               .IsRequired();

        builder.Property(a => a.TransactionId)
               .IsRequired();

        builder.Property(a => a.RuleCode)
               .HasConversion<short>()
               .IsRequired();

        builder.Property(a => a.Severity)
               .HasConversion<short>()
               .IsRequired();

        builder.Property(a => a.Status)
               .HasConversion<short>()
               .IsRequired();

        builder.Property(a => a.CreatedAt)
               .IsRequired();

        builder.Property(c => c.CreatedAt)
            .HasDefaultValueSql("NOW()")
            .ValueGeneratedOnAdd();

        builder.Property(a => a.UpdatedAt)
               .IsRequired(false);

        builder.Property(c => c.UpdatedAt)
            .HasDefaultValueSql("NOW()")
            .ValueGeneratedOnUpdate();

        builder.HasOne(a => a.Transaction)
               .WithMany(t => t.Alerts)
               .HasForeignKey(a => a.TransactionId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Client)
               .WithMany()
               .HasForeignKey(a => a.ClientId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(a => a.ClientId);
        builder.HasIndex(a => a.TransactionId);
        builder.HasIndex(a => new { a.Status, a.Severity });
        builder.HasIndex(a => a.CreatedAt);
    }
}
