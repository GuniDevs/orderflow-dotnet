namespace OrderFlow.Domain.Common;

public readonly record struct Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
            throw new DomainException("currency", "Currency must be a three letter code.");
        Amount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        Currency = currency.ToUpperInvariant();
    }

    public static Money Zero(string currency) => new(0m, currency);

    public Money Add(Money other) => new(Amount + Same(other).Amount, Currency);

    public Money Subtract(Money other) => new(Amount - Same(other).Amount, Currency);

    public Money Times(decimal factor) => new(Amount * factor, Currency);

    private Money Same(Money other) =>
        other.Currency == Currency ? other : throw new DomainException("currency", "Currencies do not match.");

    public override string ToString() => $"{Amount:0.00} {Currency}";
}
