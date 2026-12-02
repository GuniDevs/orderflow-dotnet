using OrderFlow.Domain.Common;
using OrderFlow.Domain.Customers;
using OrderFlow.Domain.Orders;

namespace OrderFlow.Application.Pricing;

public sealed record PricingContext(Order Order, Customer Customer, string? Coupon);

public interface IDiscountRule
{
    string Name { get; }
    Money Evaluate(PricingContext context);
}

public sealed class LoyaltyDiscount : IDiscountRule
{
    public string Name => "loyalty";

    public Money Evaluate(PricingContext context) => context.Order.Subtotal.Times(context.Customer.Tier switch
    {
        LoyaltyTier.Gold => 0.10m,
        LoyaltyTier.Silver => 0.05m,
        _ => 0m,
    });
}

public sealed class BulkDiscount : IDiscountRule
{
    public const int Threshold = 20;
    public string Name => "bulk";

    public Money Evaluate(PricingContext context) => context.Order.Lines
        .Where(l => l.Quantity >= Threshold)
        .Aggregate(Money.Zero(context.Order.Currency), (sum, l) => sum.Add(l.Total.Times(0.08m)));
}

public sealed class CouponDiscount : IDiscountRule
{
    private static readonly Dictionary<string, decimal> Coupons = new(StringComparer.OrdinalIgnoreCase)
    {
        ["WELCOME10"] = 0.10m,
        ["FESTIVE15"] = 0.15m,
    };

    public string Name => "coupon";

    public Money Evaluate(PricingContext context)
    {
        if (string.IsNullOrWhiteSpace(context.Coupon)) return Money.Zero(context.Order.Currency);
        return Coupons.TryGetValue(context.Coupon, out var rate)
            ? context.Order.Subtotal.Times(rate)
            : throw new DomainException("coupon", "Unknown coupon code.");
    }
}

/// <summary>Only the best single discount counts, and it never passes a quarter of the subtotal.</summary>
public sealed class PricingService(IEnumerable<IDiscountRule> rules)
{
    public const decimal MaxDiscountRate = 0.25m;

    public Money BestDiscount(PricingContext context)
    {
        var best = rules.Select(r => r.Evaluate(context).Amount).DefaultIfEmpty(0m).Max();
        var cap = context.Order.Subtotal.Times(MaxDiscountRate).Amount;
        return new Money(Math.Min(best, cap), context.Order.Currency);
    }
}
