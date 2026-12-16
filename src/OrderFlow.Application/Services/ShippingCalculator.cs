using OrderFlow.Domain.Common;
using OrderFlow.Domain.Shipping;

namespace OrderFlow.Application.Services;

public static class ShippingCalculator
{
    public const decimal FreeShippingFrom = 200m;

    public static Money Cost(ShippingZone zone, int weightGrams, Money orderTotal)
    {
        if (weightGrams <= 0) throw new DomainException("weight", "Weight must be positive.");
        if (zone != ShippingZone.International && orderTotal.Amount >= FreeShippingFrom)
            return Money.Zero(orderTotal.Currency);

        var (flat, perKilo) = zone switch
        {
            ShippingZone.Local => (3m, 0.5m),
            ShippingZone.National => (6m, 1.2m),
            _ => (20m, 4.5m),
        };
        int kilos = Math.Ceiling(weightGrams / 1000m);
        return new Money(flat + perKilo * kilos, orderTotal.Currency);
    }
}
