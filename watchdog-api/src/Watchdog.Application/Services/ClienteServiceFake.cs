using Watchdog.Application.DTOs.Requests;
using Watchdog.Application.DTOs.Responses;
using Watchdog.Application.Interfaces;
using Watchdog.Domain.Enums;

namespace Watchdog.Application.Services;

public class ClientServiceFake : IClientService
{
    public Task<PagedResponseDto<ClientResponseDto>> GetAllAsync(
        int page,
        int pageSize,
        ClientFilterRequestDto filters)
    {
        var clients = new List<ClientResponseDto>();

        return Task.FromResult(new PagedResponseDto<ClientResponseDto>
        {
            Items = clients,
            Page = page,
            PageSize = pageSize,
            TotalItems = clients.Count
        });
    }

    public Task<ClientResponseDto?> GetByIdAsync(Guid id)
        => Task.FromResult<ClientResponseDto?>(null);

    public Task<ClientResponseDto> CreateAsync(CreateClientRequestDto dto)
        => Task.FromResult(new ClientResponseDto(
            ExternalId: Guid.NewGuid(),
            Name: dto.Name,
            CountryCode: dto.CountryCode,
            RiskLevel: RiskLevel.Low,
            KycStatus: KYCStatus.Pending
        ));

    public Task<bool> UpdateRiskLevelAsync(Guid id, RiskLevel riskLevel)
        => Task.FromResult(true);

    public Task<bool> UpdateKYCStatusAsync(Guid id, KYCStatus kycStatus)
        => Task.FromResult(true);

    public Task<bool> DeleteAsync(Guid id)
        => Task.FromResult(true);
}