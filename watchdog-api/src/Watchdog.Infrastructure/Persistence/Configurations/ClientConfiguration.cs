using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Watchdog.Domain.Entities;

namespace Watchdog.Infrastructure.Persistence.Configurations;

public sealed class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
               .ValueGeneratedOnAdd();

        builder.Property(c => c.ExternalId)
               .IsRequired();

        builder.HasIndex(c => c.ExternalId)
               .IsUnique();

        builder.Property(c => c.KycStatus)
               .HasConversion<short>()
               .IsRequired();

        builder.Property(c => c.RiskLevel)
               .HasConversion<short>()
               .IsRequired();

        builder.Property(c => c.Name)
                .HasMaxLength(255)
               .IsRequired();

        builder.HasMany(c => c.Transactions)
               .WithOne(t => t.Client)
               .HasForeignKey(t => t.ClientId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.Country)
            .WithMany() 
            .HasForeignKey(c => c.CountryId) 
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.OwnsOne(
            c => c.Balance,
            mb =>
            {
                mb.Property(m => m.Value)
                  .HasColumnName("balance_value")
                  .HasColumnType("decimal(18,2)")
                  .IsRequired();

                mb.Property(m => m.CurrencyCode)
                  .HasColumnName("balance_currency_code")
                  .HasMaxLength(3)
                  .IsFixedLength()
                  .IsRequired();
            });

        builder.HasMany(c => c.Transactions)
               .WithOne(t => t.Client)
               .HasForeignKey(t => t.ClientId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.Alerts)
               .WithOne(a => a.Client)
               .HasForeignKey(a => a.ClientId)
               .OnDelete(DeleteBehavior.Restrict);

    }
}
