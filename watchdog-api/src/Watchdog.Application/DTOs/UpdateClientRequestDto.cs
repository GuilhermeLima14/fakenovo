using Watchdog.Domain.Enums;

namespace Watchdog.Application.DTOs;

public sealed record UpdateClientRequestDto(
    RiskLevel RiskLevel,
    KYCStatus KycStatus
);
