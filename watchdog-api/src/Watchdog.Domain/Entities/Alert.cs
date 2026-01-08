using Watchdog.Domain.Enums;

namespace Watchdog.Domain.Entities;

public class Alert(
    long clientId,
    long transactionId,
    RuleCode ruleCode,
    AlertSeverity severity,
    DateTime createdAt)
{
    public long Id { get; private set; }
    public long ClientId { get; set; } = clientId;
    public Client Client { get; set; } = null!;
    public long TransactionId { get; set; } = transactionId;
    public Transaction Transaction { get; set; } = null!;
    public RuleCode RuleCode { get; set; } = ruleCode;
    public AlertSeverity Severity { get; set; } = severity;
    public AlertStatus Status { get; private set; } = AlertStatus.New;
    public DateTime CreatedAt { get; private set; } = createdAt;
    public DateTime? UpdatedAt { get; private set; }

    public void MarkAsInReview()
    {
        if (Status != AlertStatus.New)
            throw new InvalidOperationException("Only new alerts can be reviewed.");

        Status = AlertStatus.Review;
    }

    public void Resolve(DateTime resolvedAt)
    {
        if (Status == AlertStatus.Resolved)
            throw new InvalidOperationException("Alert is already resolved.");

        Status = AlertStatus.Resolved;
        UpdatedAt = resolvedAt;
    }
}
