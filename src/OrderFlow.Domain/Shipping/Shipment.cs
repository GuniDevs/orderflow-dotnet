using OrderFlow.Domain.Common;

namespace OrderFlow.Domain.Shipping;

public enum ShippingZone { Local, National, International }

public sealed record Shipment(Guid Id, Guid OrderId, ShippingZone Zone, Money Cost, string TrackingCode, DateTimeOffset CreatedAt);
