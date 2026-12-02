using OrderFlow.Domain.Catalog;
using OrderFlow.Domain.Customers;
using OrderFlow.Domain.Inventory;
using OrderFlow.Domain.Orders;
using OrderFlow.Domain.Shipping;

namespace OrderFlow.Application.Abstractions;

public interface IProductRepository
{
    Task<Product?> FindAsync(string sku, CancellationToken ct = default);
    Task<IReadOnlyList<Product>> SearchAsync(string? text, int limit, CancellationToken ct = default);
    Task SaveAsync(Product product, CancellationToken ct = default);
}

public interface ICustomerRepository
{
    Task<Customer?> FindAsync(Guid id, CancellationToken ct = default);
    Task<Customer?> FindByEmailAsync(string email, CancellationToken ct = default);
    Task SaveAsync(Customer customer, CancellationToken ct = default);
}

public interface IOrderRepository
{
    Task<Order?> FindAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> ForCustomerAsync(Guid customerId, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> AllAsync(CancellationToken ct = default);
    Task SaveAsync(Order order, CancellationToken ct = default);
}

public interface IStockRepository
{
    Task<StockItem?> FindAsync(string sku, CancellationToken ct = default);
    Task<IReadOnlyList<StockItem>> AllAsync(CancellationToken ct = default);
    Task SaveAsync(StockItem item, CancellationToken ct = default);
}

public interface IShipmentRepository
{
    Task<Shipment?> ForOrderAsync(Guid orderId, CancellationToken ct = default);
    Task SaveAsync(Shipment shipment, CancellationToken ct = default);
}

public interface IClock
{
    DateTimeOffset Now { get; }
}
