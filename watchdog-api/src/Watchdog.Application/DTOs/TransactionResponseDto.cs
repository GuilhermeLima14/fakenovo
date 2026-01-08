using Watchdog.Domain.Enums;
using Watchdog.Domain.ValueObjects;

namespace Watchdog.Application.DTOs;

public sealed record TransactionResponseDto(
    long Id,
    Guid ExternalId,
    long ClientId,
    TransactionType Type,
    Money Amount,
    long CounterPartyId,
    DateTime OccurredAt,
    DateTime CreatedAt
);
