using Microsoft.EntityFrameworkCore;
using Watchdog.Domain.Entities;

namespace Watchdog.Infrastructure.Persistence;

public sealed class WatchdogContext(DbContextOptions<WatchdogContext> options) : DbContext(options)
{
    public DbSet<Client> Clients { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Alert> Alerts { get; set; }
    public DbSet<CounterParty> CounterParties { get; set; }
    public DbSet<Country> Countries { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(WatchdogContext).Assembly);
    }

}