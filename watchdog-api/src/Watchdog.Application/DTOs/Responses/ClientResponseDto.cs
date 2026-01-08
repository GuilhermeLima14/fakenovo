using Watchdog.Domain.Enums;

namespace Watchdog.Application.DTOs.Responses;

public sealed record ClientResponseDto(
    Guid ExternalId,
    string Name,
    string CountryCode,
    RiskLevel RiskLevel,
    KYCStatus KycStatus
);
