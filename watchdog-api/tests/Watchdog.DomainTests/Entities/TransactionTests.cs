using Watchdog.Domain.Entities;
using Watchdog.Domain.Enums;
using Watchdog.Domain.ValueObjects;

namespace Watchdog.DomainTests.Entities;

public class TransactionTests
{
    private static DateTime Now() =>
        DateTime.UtcNow;

    [Fact]
    public void ConstructorShouldCreateTransactionWhenArgumentsAreValid()
    {
        var clientId = 1L;
        short counterPartyId = 2;
        var amountValue = 200.00m;
        var amountCurrencyCode = "USD";
        var type = TransactionType.Deposit;
        var createdAt = Now();
        var occurredAt = createdAt.AddMinutes(-5);

        var transaction = new Transaction(
            clientId,
            type,
            new Money(amountValue, amountCurrencyCode),
            counterPartyId,
            createdAt,
            occurredAt);

        Assert.Equal(clientId, transaction.ClientId);
        Assert.Equal(counterPartyId, transaction.CounterPartyId);
        Assert.Equal(type, transaction.Type);
        Assert.Equal(amountValue, transaction.Amount.Value);
        Assert.Equal(amountCurrencyCode, transaction.Amount.CurrencyCode);
        Assert.Equal(createdAt, transaction.CreatedAt);
        Assert.Equal(occurredAt, transaction.OccurredAt);
    }

    [Fact]
    public void ConstructorShouldGenerateExternalId()
    {
        var transaction = new Transaction(
            clientId: 1,
            type: TransactionType.Transfer,
            amount: new Money(352.00m, "EUR"),
            counterPartyId: 2,
            createdAt: Now(),
            occurredAt: Now());

        Assert.NotEqual(Guid.Empty, transaction.ExternalId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ConstructorShouldThrowWhenClientIdIsInvalid(long invalidClientId)
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            new Transaction(
                invalidClientId,
                TransactionType.Transfer,
                new Money(100.00m, "USD"),
                counterPartyId: 1,
                createdAt: Now(),
                occurredAt: Now()));

        Assert.Equal("clientId", exception.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void ConstructorShouldThrowWhenCounterPartyIdIsInvalid(short invalidCounterPartyId)
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            new Transaction(
                clientId: 1,
                TransactionType.Withdraw,
                new Money(100.00m, "USD"),
                invalidCounterPartyId,
                createdAt: Now(),
                occurredAt: Now()));

        Assert.Equal("counterPartyId", exception.ParamName);
    }

    [Fact]
    public void ConstructorShouldAllowOccurredAtEarlierThanCreatedAt()
    {
        var createdAt = Now();
        var occurredAt = createdAt.AddHours(-1);

        var transaction = new Transaction(
            clientId: 1,
            TransactionType.Deposit,
            new Money(100.00m, "USD"),
            counterPartyId: 2,
            createdAt,
            occurredAt);

        Assert.True(transaction.OccurredAt < transaction.CreatedAt);
    }
}
