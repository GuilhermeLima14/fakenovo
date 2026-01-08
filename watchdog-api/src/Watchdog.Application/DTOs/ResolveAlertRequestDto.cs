using System.ComponentModel.DataAnnotations;

namespace Watchdog.Application.DTOs;

public sealed record ResolveAlertRequestDto(
    [Required]
    DateTime ResolvedAt
);
