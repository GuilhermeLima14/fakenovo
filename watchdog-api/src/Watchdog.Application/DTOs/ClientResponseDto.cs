using Watchdog.Domain.Enums;
using Watchdog.Domain.ValueObjects;

namespace Watchdog.Application.DTOs;

public sealed record ClientResponseDto(
    Guid ExternalId,
    string Name,
    string CountryCode,
    Money Balance,
    RiskLevel RiskLevel,
    KYCStatus KycStatus
);
