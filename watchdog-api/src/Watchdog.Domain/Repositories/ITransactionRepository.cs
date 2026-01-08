using Watchdog.Domain.Entities;

namespace Watchdog.Domain.Repositories;

public interface ITransactionRepository
{
    Task<Transaction?> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Transaction?> GetByExternalIdAsync(Guid externalId, CancellationToken ct = default);

    Task<IReadOnlyList<Transaction>> ListByClientIdAsync(long clientId, CancellationToken ct = default);

    Task AddAsync(Transaction transaction, CancellationToken ct = default);
    Task Remove(Transaction transaction, CancellationToken ct = default);

    Task<bool> ExistsAsync(long id, CancellationToken ct = default);
}
