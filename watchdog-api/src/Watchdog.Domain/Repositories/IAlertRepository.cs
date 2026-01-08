using System.Linq.Expressions;
using Watchdog.Domain.Entities;
using Watchdog.Domain.Enums;
using Watchdog.Shared.Pagination;

namespace Watchdog.Domain.Repositories;

public interface IAlertRepository
{
    Task<Alert?> GetByIdAsync(long id, CancellationToken ct);
    Task<IReadOnlyList<Alert>> GetByFilterAsync(Expression<Func<Alert, bool>> filter, CancellationToken ct);
    Task<PagedResult<Alert>> GetByFilterPagedAsync(Expression<Func<Alert, bool>> filter, int page, int pageSize, CancellationToken ct);
    Task<IReadOnlyList<Alert>> ListByClientIdAsync(long clientId, CancellationToken ct);
    Task<IReadOnlyList<Alert>> ListByTransactionIdAsync(long transactionId, CancellationToken ct);
    Task<IReadOnlyList<Alert>> ListOpenByClientIdAsync(long clientId, CancellationToken ct);
    Task AddAsync(Alert alert, CancellationToken ct);
    Task Update(Alert alert, CancellationToken ct);
    Task Remove(Alert alert, CancellationToken ct);
    Task<bool> ExistsAsync(long id, CancellationToken ct);
    Task<bool> ExistsForTransactionAsync(long transactionId, RuleCode ruleCode, CancellationToken ct);
}
