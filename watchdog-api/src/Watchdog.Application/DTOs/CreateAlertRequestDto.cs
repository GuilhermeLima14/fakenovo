using System.ComponentModel.DataAnnotations;
using Watchdog.Domain.Enums;

namespace Watchdog.Application.DTOs;

public sealed record CreateAlertRequestDto(
    [Required]
    long ClientId,
    [Required]
    long TransactionId,
    [Required]
    RuleCode RuleCode,
    [Required]
    AlertSeverity Severity,
    DateTime CreatedAt
);
