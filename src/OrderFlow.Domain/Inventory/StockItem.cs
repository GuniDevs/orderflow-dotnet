using OrderFlow.Domain.Common;

namespace OrderFlow.Domain.Inventory;

public sealed class StockItem
{
    public string Sku { get; }
    public int OnHand { get; private set; }
    public int Reserved { get; private set; }
    public int ReorderLevel { get; }
    public int Available => OnHand - Reserved;
    public bool NeedsReorder => Available <= ReorderLevel;

    public StockItem(string sku, int onHand, int reorderLevel, int reserved = 0)
    {
        if (onHand < 0 || reorderLevel < 0 || reserved < 0 || reserved > onHand)
            throw new DomainException("stock", "Stock numbers are not valid.");
        Sku = sku;
        OnHand = onHand;
        ReorderLevel = reorderLevel;
        Reserved = reserved;
    }

    public void Receive(int quantity) => OnHand += Positive(quantity);

    public void Reserve(int quantity)
    {
        if (Positive(quantity) > Available)
            throw new ConflictException($"Only {Available} units of {Sku} are available.");
        Reserved += quantity;
    }

    public void Release(int quantity) => Reserved -= Math.Min(Positive(quantity), Reserved);

    public void Ship(int quantity)
    {
        if (Positive(quantity) > Reserved) throw new ConflictException($"{Sku} was not reserved.");
        Reserved -= quantity;
        OnHand -= quantity;
    }

    private static int Positive(int quantity) =>
        quantity > 0 ? quantity : throw new DomainException("quantity", "Quantity must be positive.");
}
