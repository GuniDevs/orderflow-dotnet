using OrderFlow.Domain.Customers;
using OrderFlow.Domain.Orders;

namespace OrderFlow.Application.Services;

public static class LoyaltyPoints
{
    public static int For(Order order, LoyaltyTier tier)
    {
        if (order.Status is OrderStatus.Draft or OrderStatus.Cancelled) return 0;
        var multiplier = tier switch { LoyaltyTier.Gold => 3, LoyaltyTier.Silver => 2, _ => 1 };
        var points = (int)Math.Floor(order.Total.Amount / 10m) * multiplier;
        return order.Lines.Count > 5 ? points + 50 : points;
    }

    public static decimal Redeem(int points, decimal orderTotal)
    {
        if (points < 100) return 0m;
        var value = points / 100 * 5m;
        return Math.Min(value, orderTotal / 2);
    }
}
