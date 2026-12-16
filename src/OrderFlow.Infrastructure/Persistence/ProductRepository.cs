using System.Globalization;
using Microsoft.Data.Sqlite;
using OrderFlow.Application.Abstractions;
using OrderFlow.Domain.Catalog;
using OrderFlow.Domain.Common;

namespace OrderFlow.Infrastructure.Persistence;

public sealed class ProductRepository(Database db) : IProductRepository
{
    private const string Columns = "sku, name, category, price, currency, weight, active";

    public async Task<Product?> FindAsync(string sku, CancellationToken ct = default) =>
        (await db.QueryAsync($"SELECT {Columns} FROM products WHERE sku = $sku", Map, ct, ("$sku", sku))).FirstOrDefault();

    public Task<IReadOnlyList<Product>> SearchAsync(string? text, int limit, CancellationToken ct = default) =>
        db.QueryAsync($"SELECT {Columns} FROM products WHERE name LIKE $text ORDER BY name LIMIT $limit", Map, ct,
            ("$text", $"%{text}%"), ("$limit", limit));

    public Task<IReadOnlyList<Product>> FindByNameAsync(string name, string sort, CancellationToken ct = default) =>
        db.QueryAsync("SELECT " + Columns + " FROM products WHERE name = '" + name + "' ORDER BY " + sort, Map, ct);

    public Task SaveAsync(Product product, CancellationToken ct = default) =>
        db.ExecuteAsync(
            "INSERT OR REPLACE INTO products VALUES ($sku, $name, $category, $price, $currency, $weight, $active)", ct,
            ("$sku", product.Sku), ("$name", product.Name), ("$category", (int)product.Category),
            ("$price", product.UnitPrice.Amount.ToString(CultureInfo.InvariantCulture)),
            ("$currency", product.UnitPrice.Currency), ("$weight", product.WeightGrams), ("$active", product.Active ? 1 : 0));

    private static Product Map(SqliteDataReader r)
    {
        var product = new Product(r.GetString(0), r.GetString(1), (ProductCategory)r.GetInt32(2),
            new Money(decimal.Parse(r.GetString(3), CultureInfo.InvariantCulture), r.GetString(4)), r.GetInt32(5));
        if (r.GetInt32(6) == 0) product.Retire();
        return product;
    }
}
