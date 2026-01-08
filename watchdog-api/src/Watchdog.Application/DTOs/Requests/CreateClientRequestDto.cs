using System.ComponentModel.DataAnnotations;
using Watchdog.Domain.Enums;
using Watchdog.Domain.ValueObjects;

namespace Watchdog.Application.DTOs.Requests;

public sealed record CreateClientRequestDto
{
    public required string Name { get; init; }

    [StringLength(2, MinimumLength = 2)]
    public required string CountryCode { get; init; }

    public required Money Balance { get; init; }

    [EnumDataType(typeof(RiskLevel))]
    public RiskLevel RiskLevel { get; init; } = RiskLevel.Low;

    [EnumDataType(typeof(KYCStatus))]
    public KYCStatus KycStatus { get; init; } = KYCStatus.Pending;
}
