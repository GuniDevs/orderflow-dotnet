using OrderFlow.Application.Contracts;
using OrderFlow.Domain.Common;
using OrderFlow.Domain.Orders;
using OrderFlow.Domain.Shipping;
using Xunit;

namespace OrderFlow.Tests;

public class OrderFlowTests : IClassFixture<Fixture>
{
    private readonly Fixture _f;

    public OrderFlowTests(Fixture fixture) => _f = fixture;

    private async Task<Guid> CustomerAsync() =>
        (await _f.Catalog.RegisterCustomerAsync(new NewCustomer($"{Guid.NewGuid():N}@example.test", "Test Buyer"))).Id;

    [Fact]
    public async Task Placing_paying_and_shipping_moves_stock()
    {
        await _f.AddProductAsync("FLOW-1", 20m, stock: 10);
        var order = await _f.Orders.PlaceAsync(new NewOrder(await CustomerAsync(), [new NewOrderLine("FLOW-1", 4)], null));
        Assert.Equal(6, (await _f.Stock.FindAsync("FLOW-1"))!.Available);

        await _f.Orders.PayAsync(order.Id);
        var shipment = await _f.Orders.ShipAsync(order.Id, ShippingZone.Local);

        Assert.StartsWith("OF-", shipment.TrackingCode);
        Assert.Equal(6, (await _f.Stock.FindAsync("FLOW-1"))!.OnHand);
        Assert.Equal(OrderStatus.Shipped, (await _f.Orders.GetAsync(order.Id)).Status);
    }

    [Fact]
    public async Task Cancelling_releases_the_reserved_stock()
    {
        await _f.AddProductAsync("FLOW-2", 5m, stock: 8);
        var order = await _f.Orders.PlaceAsync(new NewOrder(await CustomerAsync(), [new NewOrderLine("FLOW-2", 8)], null));
        await _f.Orders.CancelAsync(order.Id, "changed mind");
        Assert.Equal(8, (await _f.Stock.FindAsync("FLOW-2"))!.Available);
    }

    [Fact]
    public async Task A_coupon_gives_its_discount()
    {
        await _f.AddProductAsync("FLOW-3", 100m);
        var order = await _f.Orders.PlaceAsync(
            new NewOrder(await CustomerAsync(), [new NewOrderLine("FLOW-3", 1)], "FESTIVE15"));
        Assert.Equal(85m, order.Total.Amount);
    }

    [Fact]
    public async Task An_unknown_product_is_refused()
    {
        var customer = await CustomerAsync();
        await Assert.ThrowsAsync<NotFoundException>(
            () => _f.Orders.PlaceAsync(new NewOrder(customer, [new NewOrderLine("NOPE-9", 1)], null)));
    }
}
