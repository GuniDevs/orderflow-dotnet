using System.Text.Json;
using OrderFlow.Application.Abstractions;
using OrderFlow.Domain.Common;
using OrderFlow.Domain.Orders;

namespace OrderFlow.Infrastructure.Persistence;

public sealed class OrderRepository(Database db) : IOrderRepository
{
    private sealed record LineRow(string Sku, int Quantity, decimal Price, int Weight);

    private sealed record OrderRow(Guid Id, Guid CustomerId, string Currency, DateTimeOffset CreatedAt, decimal Discount,
        List<LineRow> Lines, List<StatusChange> History);

    public async Task<Order?> FindAsync(Guid id, CancellationToken ct = default) =>
        (await db.QueryAsync("SELECT body FROM orders WHERE id = $id", r => Rebuild(r.GetString(0)), ct,
            ("$id", id.ToString()))).FirstOrDefault();

    public Task<IReadOnlyList<Order>> ForCustomerAsync(Guid customerId, CancellationToken ct = default) =>
        db.QueryAsync("SELECT body FROM orders WHERE customer_id = $id", r => Rebuild(r.GetString(0)), ct,
            ("$id", customerId.ToString()));

    public Task<IReadOnlyList<Order>> AllAsync(CancellationToken ct = default) =>
        db.QueryAsync("SELECT body FROM orders", r => Rebuild(r.GetString(0)), ct);

    public Task SaveAsync(Order order, CancellationToken ct = default)
    {
        var row = new OrderRow(order.Id, order.CustomerId, order.Currency, order.CreatedAt, order.Discount.Amount,
            order.Lines.Select(l => new LineRow(l.Sku, l.Quantity, l.UnitPrice.Amount, l.WeightGrams)).ToList(),
            order.History.ToList());
        return db.ExecuteAsync("INSERT OR REPLACE INTO orders VALUES ($id, $customer, $body)", ct,
            ("$id", order.Id.ToString()), ("$customer", order.CustomerId.ToString()), ("$body", JsonSerializer.Serialize(row)));
    }

    // Replays the saved lines and status changes, so a stored order passes the same rules as a new one.
    private static Order Rebuild(string body)
    {
        var row = JsonSerializer.Deserialize<OrderRow>(body) ?? throw new InvalidOperationException("Empty order row.");
        var order = new Order(row.Id, row.CustomerId, row.Currency, row.CreatedAt);
        foreach (var l in row.Lines) order.AddLine(l.Sku, l.Quantity, new Money(l.Price, row.Currency), l.Weight);
        order.ApplyDiscount(new Money(row.Discount, row.Currency));
        foreach (var change in row.History) order.MoveTo(change.To, change.At, change.Note);
        return order;
    }
}
