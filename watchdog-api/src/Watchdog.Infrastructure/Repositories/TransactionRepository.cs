using Microsoft.EntityFrameworkCore;
using Watchdog.Domain.Entities;
using Watchdog.Domain.Repositories;
using Watchdog.Infrastructure.Persistence;

namespace Watchdog.Infrastructure.Repositories;

public sealed class TransactionRepository : ITransactionRepository
{
    private readonly WatchdogContext _db;

    public TransactionRepository(WatchdogContext db) => _db = db;

    public Task<Transaction?> GetByIdAsync(long id, CancellationToken ct = default)
        => _db.Transactions.FirstOrDefaultAsync(t => t.Id == id, ct);

    public Task<Transaction?> GetByExternalIdAsync(Guid externalId, CancellationToken ct = default)
        => _db.Transactions.FirstOrDefaultAsync(t => t.ExternalId == externalId, ct);

    public async Task<IReadOnlyList<Transaction>> ListByClientIdAsync(long clientId, CancellationToken ct = default)
        => await _db.Transactions
            .AsNoTracking()
            .Where(t => t.ClientId == clientId)
            .OrderByDescending(t => t.OccurredAt)
            .ToListAsync(ct);

    public Task AddAsync(Transaction transaction, CancellationToken ct = default){
        _db.Transactions.AddAsync(transaction, ct);
        return _db.SaveChangesAsync(ct);
    }

    public Task Remove(Transaction transaction, CancellationToken ct = default)
    {
        _db.Transactions.Remove(transaction);
        return _db.SaveChangesAsync(ct);
    }

    public Task<bool> ExistsAsync(long id, CancellationToken ct = default)
        => _db.Transactions.AnyAsync(t => t.Id == id, ct);
}
