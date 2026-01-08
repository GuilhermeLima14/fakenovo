using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Watchdog.Domain.Entities;
using Watchdog.Domain.Enums;
using Watchdog.Domain.Repositories;
using Watchdog.Infrastructure.Persistence;
using Watchdog.Shared.Pagination;

namespace Watchdog.Infrastructure.Repositories;

public sealed class AlertRepository(WatchdogContext db) : IAlertRepository
{
    private readonly WatchdogContext _db = db;

    public Task<Alert?> GetByIdAsync(long id, CancellationToken ct = default)
        => _db.Alerts.FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<IReadOnlyList<Alert>> GetByFilterAsync(Expression<Func<Alert, bool>> filter, CancellationToken ct)
    {
        return await _db.Alerts
            .AsNoTracking()
            .Where(filter)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(ct);
    }
    public async Task<PagedResult<Alert>> GetByFilterPagedAsync(Expression<Func<Alert, bool>> filter, int page, int pageSize, CancellationToken ct = default)
    {
        if (page <= 0) page = 1;
        if (pageSize <= 0) pageSize = 20;

        var query = _db.Alerts
            .AsNoTracking()
            .Where(filter);

        var items = await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<Alert>(
            items,
            page,
            pageSize
        );
    }

    public async Task<IReadOnlyList<Alert>> ListByClientIdAsync(long clientId, CancellationToken ct = default)
        => await _db.Alerts
            .AsNoTracking()
            .Where(a => a.ClientId == clientId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Alert>> ListByTransactionIdAsync(long transactionId, CancellationToken ct = default)
        => await _db.Alerts
            .AsNoTracking()
            .Where(a => a.TransactionId == transactionId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Alert>> ListOpenByClientIdAsync(long clientId, CancellationToken ct = default)
        => await _db.Alerts
            .AsNoTracking()
            .Where(a => a.ClientId == clientId && a.Status != AlertStatus.Resolved)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(ct);

    public async Task AddAsync(Alert alert, CancellationToken ct = default)
    {
        await _db.Alerts.AddAsync(alert, ct).AsTask();
        await _db.SaveChangesAsync(ct);
    }

    public Task Update(Alert alert, CancellationToken ct = default)
    {
        _db.Alerts.Update(alert);
        return _db.SaveChangesAsync(ct);
    }

    public Task Remove(Alert alert, CancellationToken ct = default)
    {
        _db.Alerts.Remove(alert);
        return _db.SaveChangesAsync(ct);
    }

    public Task<bool> ExistsAsync(long id, CancellationToken ct = default)
        => _db.Alerts.AnyAsync(a => a.Id == id, ct);

    public Task<bool> ExistsForTransactionAsync(long transactionId, RuleCode ruleCode, CancellationToken ct = default)
        => _db.Alerts.AnyAsync(a => a.TransactionId == transactionId && a.RuleCode == ruleCode, ct);
}
