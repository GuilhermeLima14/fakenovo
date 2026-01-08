using Watchdog.Domain.Enums;

namespace Watchdog.Application.DTOs;

public sealed record AlertResponseDto(
    long Id,
    long ClientId,
    long TransactionId,
    RuleCode RuleCode,
    AlertSeverity Severity,
    AlertStatus Status,
    DateTime CreatedAt,
    DateTime? ResolvedAt
);
