using System.Security.Cryptography;
using System.Text;
using Watchdog.Domain.Enums;
using Watchdog.Domain.ValueObjects;

namespace Watchdog.Domain.Entities;

public class Transaction
{
    public long Id { get; private set; }
    public Guid ExternalId { get; private set; }
    public long ClientId { get; set; }
    public Client Client { get; set; } = null!;
    public TransactionType Type { get; set; }
    public Money Amount { get; set; }
    public byte? CounterPartyId { get; set; }
    public CounterParty? CounterParty { get; set; }
    public DateTime OccurredAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<Alert> Alerts { get; set; } = [];
    public string Hash { get; set; } = null!;
    public string? Comment { get; private set; }


#pragma warning disable 
    private Transaction() { }
#pragma warning restore

    public Transaction(
        long clientId,
        TransactionType type,
        Money amount,
        byte counterPartyId,
        DateTime createdAt,
        DateTime occurredAt)
    {
        ClientId = clientId;
        ExternalId = Guid.NewGuid();
        Type = type;
        Amount = amount;
        CounterPartyId = counterPartyId;
        OccurredAt = occurredAt;
        CreatedAt = createdAt;
        Hash = GenerateHash();
    }

    private string GenerateHash()
    {
        var raw = $"{ClientId}|{CounterPartyId}|{Type}|{Amount.Value}|{Amount.CurrencyCode}|{OccurredAt:O}";

        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(raw));

        return Convert.ToHexString(bytes);
    }
}
