using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Watchdog.Domain.Entities;

namespace Watchdog.Infrastructure.Persistence.Configurations;

public sealed class CounterPartyConfiguration : IEntityTypeConfiguration<CounterParty>
{
    public void Configure(EntityTypeBuilder<CounterParty> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.HasOne(c => c.Country)
            .WithMany() 
            .HasForeignKey(c => c.CountryId) 
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}