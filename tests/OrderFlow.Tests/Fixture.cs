using Microsoft.Data.Sqlite;
using OrderFlow.Application.Abstractions;
using OrderFlow.Application.Contracts;
using OrderFlow.Application.Pricing;
using OrderFlow.Application.Services;
using OrderFlow.Domain.Catalog;
using OrderFlow.Infrastructure.Persistence;
using Xunit;

namespace OrderFlow.Tests;

public sealed class FixedClock : IClock
{
    public DateTimeOffset Now { get; set; } = new(2026, 1, 15, 9, 0, 0, TimeSpan.Zero);
}

/// <summary>The real services over a temporary SQLite file.</summary>
public sealed class Fixture : IAsyncLifetime
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"orderflow-{Guid.NewGuid():N}.db");

    public CatalogService Catalog { get; private set; } = null!;
    public OrderService Orders { get; private set; } = null!;
    public ReportService Reports { get; private set; } = null!;
    public IStockRepository Stock { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        var db = new Database($"Data Source={_path}");
        await db.InitialiseAsync();
        var products = new ProductRepository(db);
        var customers = new CustomerRepository(db);
        var orders = new OrderRepository(db);
        Stock = new StockRepository(db);
        Catalog = new CatalogService(products, Stock, customers);
        var pricing = new PricingService([new LoyaltyDiscount(), new BulkDiscount(), new CouponDiscount()]);
        Orders = new OrderService(orders, products, customers, Stock, new ShipmentRepository(db), pricing, new FixedClock());
        Reports = new ReportService(orders, Stock);
    }

    public Task DisposeAsync()
    {
        SqliteConnection.ClearAllPools();
        File.Delete(_path);
        return Task.CompletedTask;
    }

    public Task AddProductAsync(string sku, decimal price, int stock = 100) =>
        Catalog.AddProductAsync(new NewProduct(sku, $"Item {sku}", ProductCategory.General, price, 500, stock, 5));
}
