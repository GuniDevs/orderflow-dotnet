using System.Text.Json;
using OrderFlow.Application.Abstractions;
using OrderFlow.Domain.Common;
using OrderFlow.Domain.Shipping;

namespace OrderFlow.Infrastructure.Persistence;

public sealed class ShipmentRepository(Database db) : IShipmentRepository
{
    private sealed record ShipmentRow(Guid Id, Guid OrderId, ShippingZone Zone, decimal Cost, string Currency,
        string Tracking, DateTimeOffset CreatedAt);

    public async Task<Shipment?> ForOrderAsync(Guid orderId, CancellationToken ct = default) =>
        (await db.QueryAsync("SELECT body FROM shipments WHERE order_id = $id", r =>
        {
            var row = JsonSerializer.Deserialize<ShipmentRow>(r.GetString(0))!;
            return new Shipment(row.Id, row.OrderId, row.Zone, new Money(row.Cost, row.Currency), row.Tracking, row.CreatedAt);
        }, ct, ("$id", orderId.ToString()))).FirstOrDefault();

    public Task SaveAsync(Shipment shipment, CancellationToken ct = default)
    {
        var row = new ShipmentRow(shipment.Id, shipment.OrderId, shipment.Zone, shipment.Cost.Amount,
            shipment.Cost.Currency, shipment.TrackingCode, shipment.CreatedAt);
        return db.ExecuteAsync("INSERT OR REPLACE INTO shipments VALUES ($id, $body)", ct,
            ("$id", shipment.OrderId.ToString()), ("$body", JsonSerializer.Serialize(row)));
    }
}
