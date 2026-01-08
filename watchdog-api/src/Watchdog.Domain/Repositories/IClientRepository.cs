using Watchdog.Domain.Entities;

namespace Watchdog.Domain.Repositories;

public interface IClientRepository
{
    Task<Client?> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Client?> GetByExternalIdAsync(Guid externalId, CancellationToken ct = default);
    Task<IReadOnlyList<Client>> ListAsync(CancellationToken ct = default);

    Task AddAsync(Client client, CancellationToken ct = default);
    Task Update(Client client, CancellationToken ct = default);
    Task Remove(Client client, CancellationToken ct = default);

    Task<bool> ExistsAsync(long id, CancellationToken ct = default);
}
