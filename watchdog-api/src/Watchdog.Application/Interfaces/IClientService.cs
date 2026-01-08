using Watchdog.Application.DTOs.Requests;
using Watchdog.Application.DTOs.Responses;
using Watchdog.Domain.Enums;

namespace Watchdog.Application.Interfaces;

public interface IClientService
{
    Task<PagedResponseDto<ClientResponseDto>> GetAllAsync(
    int page,
    int pageSize,
    ClientFilterRequestDto filters
);

    Task<ClientResponseDto?> GetByIdAsync(Guid id);
    Task<ClientResponseDto> CreateAsync(CreateClientRequestDto dto);
    Task<bool> UpdateRiskLevelAsync(Guid id, RiskLevel riskLevel);
    Task<bool> UpdateKYCStatusAsync(Guid id, KYCStatus kycStatus);
    Task<bool> DeleteAsync(Guid id);
}