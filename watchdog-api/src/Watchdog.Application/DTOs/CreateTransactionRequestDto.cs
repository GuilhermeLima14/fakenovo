using System.ComponentModel.DataAnnotations;
using Watchdog.Domain.Enums;
using Watchdog.Domain.ValueObjects;

namespace Watchdog.Application.DTOs;

public sealed record CreateTransactionRequestDto(
    [Required]
    long ClientId,
    [Required]
    [EnumDataType(typeof(TransactionType))]
    TransactionType Type,
    [Required]
    Money Amount,
    [Required]
    long CounterPartyId,
    DateTime OccurredAt,
    DateTime CreatedAt
);
