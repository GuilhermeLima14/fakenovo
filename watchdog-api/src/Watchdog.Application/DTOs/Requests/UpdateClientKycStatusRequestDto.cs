using Watchdog.Domain.Enums;

namespace Watchdog.Application.DTOs.Requests;

public sealed record UpdateClientKycStatusRequestDto(
    KYCStatus KycStatus
);