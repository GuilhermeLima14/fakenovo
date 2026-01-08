using System;
using Watchdog.Domain.Entities;
using Watchdog.Domain.Enums;
using Watchdog.Domain.ValueObjects;

namespace Watchdog.DomainTests.Entities;

public class ClientTests
{
    [Fact]
    public void ShouldCreateClientWithValidData()
    {
        var client = new Client(
            name: "John Doe",
            countryCode: "US",
            balance: new Money(200.00m, "USD"),
            riskLevel: RiskLevel.Low,
            kycStatus: KYCStatus.Pending
        );

        Assert.NotNull(client);
        Assert.Equal("John Doe", client.Name);
        Assert.Equal("US", client.CountryCode);
        Assert.Equal(RiskLevel.Low, client.RiskLevel);
        Assert.Equal(KYCStatus.Pending, client.KycStatus);
        Assert.NotEqual(Guid.Empty, client.ExternalId);
    }

    [Fact]
    public void ShouldGenerateUniqueExternalIdOnCreation()
    {
        var client1 = new Client(
            name: "John Doe",
            countryCode: "US",
            balance: new Money(200.00m, "USD"),
            riskLevel: RiskLevel.Low,
            kycStatus: KYCStatus.Pending
        );
        var client2 = new Client(
            name: "Joao Silva",
            countryCode: "BR",
            balance: new Money(250.00m, "BRL"),
            riskLevel: RiskLevel.Low,
            kycStatus: KYCStatus.Pending
        );

        Assert.NotEqual(client1.ExternalId, client2.ExternalId);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void ShouldThrowWhenNameIsInvalid(string invalidName)
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            new Client(
                invalidName,
                "US",
                new Money(200.00m, "USD"),
                RiskLevel.Low,
                KYCStatus.Pending
            )
        );

        Assert.Equal("name", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("U")]
    [InlineData("USA")]
    public void ShouldThrowWhenCountryCodeIsInvalid(string invalidCountryCode)
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            new Client(
                "John Doe",
                invalidCountryCode,
                new Money(320.00m, "USD"),
                RiskLevel.Low,
                KYCStatus.Pending
            )
        );

        Assert.Equal("countryCode", exception.ParamName);
    }

    [Fact]
    public void ShouldUpdateRiskLevel()
    {
        var client = new Client(
            name: "Joao Silva",
            countryCode: "BR",
            balance: new Money(250.00m, "BRL"),
            riskLevel: RiskLevel.Low,
            kycStatus: KYCStatus.Pending
        );

        client.UpdateRiskLevel(RiskLevel.High);

        Assert.Equal(RiskLevel.High, client.RiskLevel);
    }

    [Fact]
    public void ShouldUpdateKycStatus()
    {
        var client = new Client(
            name: "Joao Silva",
            countryCode: "BR",
            balance: new Money(250.00m, "BRL"),
            riskLevel: RiskLevel.Low,
            kycStatus: KYCStatus.Pending
        );

        client.UpdateKYCStatus(KYCStatus.Verified);

        Assert.Equal(KYCStatus.Verified, client.KycStatus);
    }

    [Fact]
    public void ExternalIdShouldNotChangeAfterCreation()
    {
        var client = new Client(
            name: "Joao Silva",
            countryCode: "BR",
            balance: new Money(250.00m, "BRL"),
            riskLevel: RiskLevel.Low,
            kycStatus: KYCStatus.Pending
        );
        var externalId = client.ExternalId;

        client.UpdateRiskLevel(RiskLevel.High);
        client.UpdateKYCStatus(KYCStatus.Rejected);

        Assert.Equal(externalId, client.ExternalId);
    }
}
