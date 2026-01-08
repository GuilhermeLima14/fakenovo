namespace Watchdog.Domain.ValueObjects;

public record Money
{
    public decimal Value { get; init; }
    public string CurrencyCode { get; init; }

    public Money(decimal value, string currencyCode)
    {
        if (value < 0)
            throw new ArgumentException("Money value cannot be negative.", nameof(value));
        if (currencyCode.Length != 3)
            throw new ArgumentException("Currency code must be 3 characters long (ISO-4217).", nameof(currencyCode));

        Value = value;
        CurrencyCode = currencyCode;
    }
}