using Microsoft.EntityFrameworkCore;
using Watchdog.Domain.Entities;
using Watchdog.Domain.Repositories;
using Watchdog.Infrastructure.Persistence;

namespace Watchdog.Infrastructure.Repositories;

public sealed class ClientRepository : IClientRepository
{
    private readonly WatchdogContext _db;

    public ClientRepository(WatchdogContext db) => _db = db;

    public Task<Client?> GetByIdAsync(long id, CancellationToken ct = default)
        => _db.Clients.FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<Client?> GetByExternalIdAsync(Guid externalId, CancellationToken ct = default)
        => _db.Clients.FirstOrDefaultAsync(c => c.ExternalId == externalId, ct);

    public async Task<IReadOnlyList<Client>> ListAsync(CancellationToken ct = default)
        => await _db.Clients.AsNoTracking().ToListAsync(ct);

    public Task AddAsync(Client client, CancellationToken ct = default){
        _db.Clients.AddAsync(client, ct); 
        return _db.SaveChangesAsync(ct);
    }
    public Task Update(Client client, CancellationToken ct = default) {
        _db.Clients.Update(client);
        return _db.SaveChangesAsync(ct);
        }

    public Task Remove(Client client, CancellationToken ct = default) {
        _db.Clients.Remove(client);
        return _db.SaveChangesAsync(ct);
    }

    public Task<bool> ExistsAsync(long id, CancellationToken ct = default)
        => _db.Clients.AnyAsync(c => c.Id == id, ct);
}
