using System.ComponentModel.DataAnnotations;

namespace Watchdog.Application.DTOs.Requests;

public sealed record PagedRequestDto
{
    private const int MaxPageSize = 100;

    [Range(1, int.MaxValue, ErrorMessage = "Page must be greater than or equal to 1.")]
    public int Page { get; init; } = 1;

    [Range(1, MaxPageSize, ErrorMessage = "PageSize must be between 1 and 100.")]
    public int PageSize { get; init; } = 10;
}
