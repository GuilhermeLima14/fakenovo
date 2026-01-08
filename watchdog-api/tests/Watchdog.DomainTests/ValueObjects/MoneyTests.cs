using Watchdog.Domain.ValueObjects;

namespace Watchdog.DomainTests.ValueObjects;

public class MoneyTests
{
    [Fact]
    public void ConstructorShouldCreateMoneyWhenArgumentsAreValid()
    {
        var value = 100.50m;
        var currency = "USD";

        var money = new Money(value, currency);

        Assert.Equal(value, money.Value);
        Assert.Equal(currency, money.CurrencyCode);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(-10)]
    public void ConstructorShouldThrowWhenValueIsNegative(decimal invalidValue)
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            new Money(invalidValue, "USD"));

        Assert.Equal("value", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("U")]
    [InlineData("US")]
    [InlineData("USDD")]
    public void ConstructorShouldThrowWhenCurrencyCodeLengthIsInvalid(string invalidCurrency)
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            new Money(10m, invalidCurrency));

        Assert.Equal("currencyCode", exception.ParamName);
    }

    [Fact]
    public void MoneyShouldBeImmutable()
    {
        var money = new Money(10m, "EUR");

        var updated = money with { Value = 20m };

        Assert.Equal(10m, money.Value);
        Assert.Equal(20m, updated.Value);
    }

    [Fact]
    public void MoneyWithSameValuesShouldBeEqual()
    {
        var m1 = new Money(50m, "GBP");
        var m2 = new Money(50m, "GBP");

        Assert.Equal(m1, m2);
        Assert.True(m1 == m2);
    }

    [Fact]
    public void MoneyWithDifferentCurrencyShouldNotBeEqual()
    {
        var usd = new Money(10m, "USD");
        var eur = new Money(10m, "EUR");

        Assert.NotEqual(usd, eur);
    }

    [Fact]
    public void MoneyWithDifferentValueShouldNotBeEqual()
    {
        var m1 = new Money(10m, "USD");
        var m2 = new Money(20m, "USD");

        Assert.NotEqual(m1, m2);
    }
}
