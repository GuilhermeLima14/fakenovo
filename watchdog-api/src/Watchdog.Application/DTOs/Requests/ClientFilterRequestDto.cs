using System.ComponentModel.DataAnnotations;
using Watchdog.Domain.Enums;
using Watchdog.Domain.ValueObjects;

namespace Watchdog.Application.DTOs.Requests;


public class ClientFilterRequestDto
{
    public string? Name { get; set; }
    public string? Country { get; set; }
    public RiskLevel? RiskLevel { get; set; }
    public KYCStatus? KycStatus { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}