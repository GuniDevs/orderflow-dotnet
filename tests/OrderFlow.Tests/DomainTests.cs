using OrderFlow.Application.Services;
using OrderFlow.Domain.Common;
using OrderFlow.Domain.Inventory;
using OrderFlow.Domain.Orders;
using OrderFlow.Domain.Shipping;
using Xunit;

namespace OrderFlow.Tests;

public class DomainTests
{
    private static Order NewOrder() => new(Guid.NewGuid(), Guid.NewGuid(), "USD", DateTimeOffset.UnixEpoch);

    [Fact]
    public void Lines_for_the_same_product_are_merged()
    {
        var order = NewOrder();
        order.AddLine("A-1", 2, new Money(10, "USD"), 100);
        order.AddLine("A-1", 3, new Money(10, "USD"), 100);
        Assert.Equal(5, Assert.Single(order.Lines).Quantity);
        Assert.Equal(50m, order.Total.Amount);
    }

    [Fact]
    public void An_empty_order_cannot_be_placed() =>
        Assert.Throws<ConflictException>(() => NewOrder().MoveTo(OrderStatus.Placed, DateTimeOffset.UnixEpoch));

    [Fact]
    public void Money_in_two_currencies_cannot_be_added() =>
        Assert.Throws<DomainException>(() => new Money(1, "USD").Add(new Money(1, "EUR")));

    [Fact]
    public void Stock_cannot_be_over_reserved() =>
        Assert.Throws<ConflictException>(() => new StockItem("A-1", 3, 1).Reserve(4));

    [Theory]
    [InlineData(ShippingZone.Local, 1500, 50, 4)]
    [InlineData(ShippingZone.National, 900, 50, 7.2)]
    [InlineData(ShippingZone.National, 900, 250, 0)]
    [InlineData(ShippingZone.International, 2000, 250, 29)]
    public void Shipping_cost_follows_zone_weight_and_total(ShippingZone zone, int grams, double total, double expected) =>
        Assert.Equal((decimal)expected, ShippingCalculator.Cost(zone, grams, new Money((decimal)total, "USD")).Amount);
}
