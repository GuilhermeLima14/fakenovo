using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Watchdog.Domain.Entities;

namespace Watchdog.Infrastructure.Persistence.Configurations;

public sealed class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .ValueGeneratedOnAdd();

        builder.Property(t => t.ExternalId)
            .IsRequired();

        builder.HasIndex(t => t.ExternalId)
            .IsUnique();

        builder.Property(t => t.Type)
            .HasConversion<short>()
            .IsRequired();

        builder.Property(t => t.OccurredAt)
            .IsRequired();

        builder.Property(t => t.CreatedAt)
            .IsRequired();

        builder.Property(t => t.ClientId)
            .IsRequired();

        builder.HasOne(t => t.Client)
            .WithMany(c => c.Transactions)
            .HasForeignKey(t => t.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(t => t.CounterPartyId)
            .IsRequired();

        builder.HasOne(t => t.CounterParty)
            .WithMany()
            .HasForeignKey(t => t.CounterPartyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.OwnsOne(
            t => t.Amount,
            mb =>
            {
                mb.Property(m => m.Value)
                    .HasColumnName("amount_value")
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();

                mb.Property(m => m.CurrencyCode)
                    .HasColumnName("amount_currency_code")
                    .HasMaxLength(3)
                    .IsFixedLength()
                    .IsRequired();
            });

        builder.HasMany(t => t.Alerts)
            .WithOne(a => a.Transaction)
            .HasForeignKey(a => a.TransactionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(t => t.Comment)
            .HasMaxLength(500)
            .IsUnicode()
            .IsRequired(false);

        builder.HasIndex(t => new { t.ClientId, t.OccurredAt });
        builder.HasIndex(t => t.CreatedAt);

        builder.Property(t => t.Hash)
            .HasMaxLength(64)
            .IsFixedLength()
            .IsRequired();

        builder.HasIndex(t => t.Hash)
            .IsUnique();
    }
}
