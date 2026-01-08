using Watchdog.Domain.Enums;
using Watchdog.Domain.ValueObjects;

namespace Watchdog.Domain.Entities;

public class Client
{
    public long Id { get; private set; }
    public Guid ExternalId { get; private set; }
    public ICollection<Transaction> Transactions { get; set; } = [];
    public ICollection<Alert> Alerts { get; set; } = [];
    public string Name { get; set; }
    public byte CountryId { get; set; }
    public Country Country { get; set; }
    public Money Balance { get; set; }
    public RiskLevel RiskLevel { get; set; }
    public KYCStatus KycStatus { get; set; }

#pragma warning disable
    private Client() { }
#pragma warning restore


    public Client(
        string name,
        Country country,
        Money balance,
        RiskLevel riskLevel,
        KYCStatus kycStatus)
    {
        ExternalId = Guid.NewGuid();
        Name = name;
        Balance = balance;
        Country = country;
        RiskLevel = riskLevel;
        KycStatus = kycStatus;
    }

}
