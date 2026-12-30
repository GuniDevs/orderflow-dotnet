using FluentValidation;
using OrderFlow.Application.Abstractions;
using OrderFlow.Application.Contracts;
using OrderFlow.Domain.Catalog;
using OrderFlow.Domain.Common;
using OrderFlow.Domain.Customers;
using OrderFlow.Domain.Inventory;

namespace OrderFlow.Application.Services;

public sealed class CatalogService(IProductRepository products, IStockRepository stock, ICustomerRepository customers)
{
    private static readonly NewProductValidator ProductValidator = new();

    public async Task<Product> AddProductAsync(NewProduct input, CancellationToken ct = default)
    {
        ProductValidator.ValidateAndThrow(input);
        if (await products.FindAsync(input.Sku.ToUpperInvariant(), ct) is not null)
            throw new ConflictException($"Product {input.Sku} already exists.");
        var product = new Product(input.Sku, input.Name, input.Category, new Money(input.Price, "USD"), input.WeightGrams);
        await products.SaveAsync(product, ct);
        await stock.SaveAsync(new StockItem(product.Sku, input.InitialStock, input.ReorderLevel), ct);
        return product;
    }

    public Task<IReadOnlyList<Product>> SearchAsync(string? text, int limit, CancellationToken ct = default) =>
        products.SearchAsync(text, Math.Clamp(limit, 1, 100), ct);

    public async Task<Customer> RegisterCustomerAsync(NewCustomer input, CancellationToken ct = default)
    {
        var customer = new Customer(Guid.NewGuid(), input.Email, input.Name);
        if (await customers.FindByEmailAsync(customer.Email, ct) is not null)
            throw new ConflictException("That email address is already registered.");
        await customers.SaveAsync(customer, ct);
        return customer;
    }

    public async Task<StockItem> RestockAsync(string sku, int quantity, CancellationToken ct = default)
    {
        var item = await stock.FindAsync(sku.ToUpperInvariant(), ct) ?? throw new NotFoundException("Stock", sku);
        item.Receive(quantity);
        await stock.SaveAsync(item, ct);
        return item;
    }

    public async Task<Product> RetireAsync(string sku, CancellationToken ct = default)
    {
        var product = await products.FindAsync(sku.ToUpperInvariant(), ct) ?? throw new NotFoundException("Product", sku);
        product.Retire();
        await products.SaveAsync(product, ct);
        return product;
    }
}
