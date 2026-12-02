using FluentValidation;
using OrderFlow.Application.Abstractions;
using OrderFlow.Application.Contracts;
using OrderFlow.Application.Pricing;
using OrderFlow.Domain.Common;
using OrderFlow.Domain.Inventory;
using OrderFlow.Domain.Orders;
using OrderFlow.Domain.Shipping;

namespace OrderFlow.Application.Services;

public sealed class OrderService(
    IOrderRepository orders,
    IProductRepository products,
    ICustomerRepository customers,
    IStockRepository stock,
    IShipmentRepository shipments,
    PricingService pricing,
    IClock clock)
{
    private static readonly NewOrderValidator Validator = new();

    public async Task<Order> PlaceAsync(NewOrder input, CancellationToken ct = default)
    {
        Validator.ValidateAndThrow(input);
        var customer = await customers.FindAsync(input.CustomerId, ct)
            ?? throw new NotFoundException("Customer", input.CustomerId);
        var order = new Order(Guid.NewGuid(), customer.Id, "USD", clock.Now);
        var reserved = new List<StockItem>();

        foreach (var group in input.Lines.GroupBy(l => l.Sku.ToUpperInvariant()))
        {
            var product = await products.FindAsync(group.Key, ct) ?? throw new NotFoundException("Product", group.Key);
            if (!product.Active) throw new ConflictException($"{product.Sku} is no longer sold.");
            var quantity = group.Sum(l => l.Quantity);
            order.AddLine(product.Sku, quantity, product.UnitPrice, product.WeightGrams);
            var item = await stock.FindAsync(product.Sku, ct) ?? throw new NotFoundException("Stock", product.Sku);
            item.Reserve(quantity);
            reserved.Add(item);
        }

        order.ApplyDiscount(pricing.BestDiscount(new PricingContext(order, customer, input.Coupon)));
        order.MoveTo(OrderStatus.Placed, clock.Now);

        // Stock is saved only after every line could be reserved.
        foreach (var item in reserved) await stock.SaveAsync(item, ct);
        await orders.SaveAsync(order, ct);
        return order;
    }

    public async Task<Order> GetAsync(Guid id, CancellationToken ct = default) =>
        await orders.FindAsync(id, ct) ?? throw new NotFoundException("Order", id);

    public async Task<Order> PayAsync(Guid id, CancellationToken ct = default)
    {
        var order = await GetAsync(id, ct);
        order.MoveTo(OrderStatus.Paid, clock.Now);
        await orders.SaveAsync(order, ct);

        var customer = await customers.FindAsync(order.CustomerId, ct)
            ?? throw new NotFoundException("Customer", order.CustomerId);
        var spend = (await orders.ForCustomerAsync(customer.Id, ct))
            .Where(o => o.Status is OrderStatus.Paid or OrderStatus.Shipped or OrderStatus.Delivered)
            .Sum(o => o.Total.Amount);
        customer.Promote(spend);
        await customers.SaveAsync(customer, ct);
        return order;
    }

    public async Task<Order> CancelAsync(Guid id, string? reason, CancellationToken ct = default)
    {
        var order = await GetAsync(id, ct);
        order.MoveTo(OrderStatus.Cancelled, clock.Now, reason);
        foreach (var line in order.Lines)
        {
            var item = await stock.FindAsync(line.Sku, ct);
            if (item is null) continue;
            item.Release(line.Quantity);
            await stock.SaveAsync(item, ct);
        }
        await orders.SaveAsync(order, ct);
        return order;
    }

    public async Task<Shipment> ShipAsync(Guid id, ShippingZone zone, CancellationToken ct = default)
    {
        var order = await GetAsync(id, ct);
        order.MoveTo(OrderStatus.Shipped, clock.Now);
        foreach (var line in order.Lines)
        {
            var item = await stock.FindAsync(line.Sku, ct) ?? throw new NotFoundException("Stock", line.Sku);
            item.Ship(line.Quantity);
            await stock.SaveAsync(item, ct);
        }
        var shipment = new Shipment(Guid.NewGuid(), order.Id, zone,
            ShippingCalculator.Cost(zone, order.TotalWeightGrams, order.Total),
            $"OF-{order.Id.ToString("N")[..10].ToUpperInvariant()}", clock.Now);
        await shipments.SaveAsync(shipment, ct);
        await orders.SaveAsync(order, ct);
        return shipment;
    }
}
