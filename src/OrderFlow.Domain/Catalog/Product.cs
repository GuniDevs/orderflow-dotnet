using OrderFlow.Domain.Common;

namespace OrderFlow.Domain.Catalog;

public enum ProductCategory { General, Electronics, Grocery, Furniture }

public sealed class Product
{
    public string Sku { get; }
    public string Name { get; }
    public ProductCategory Category { get; }
    public Money UnitPrice { get; private set; }
    public int WeightGrams { get; }
    public bool Active { get; private set; } = true;

    public Product(string sku, string name, ProductCategory category, Money unitPrice, int weightGrams)
    {
        if (string.IsNullOrWhiteSpace(sku)) throw new DomainException("sku", "SKU is required.");
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("name", "Name is required.");
        if (unitPrice.Amount <= 0) throw new DomainException("price", "Price must be positive.");
        if (weightGrams <= 0) throw new DomainException("weight", "Weight must be positive.");
        Sku = sku.Trim().ToUpperInvariant();
        Name = name.Trim();
        Category = category;
        UnitPrice = unitPrice;
        WeightGrams = weightGrams;
    }

    public void Reprice(Money price)
    {
        if (price.Amount <= 0) throw new DomainException("price", "Price must be positive.");
        UnitPrice = price;
    }

    public void Retire() => Active = false;
}
