using OrderFlow.Domain.Common;

namespace OrderFlow.Domain.Orders;

public sealed record OrderLine(string Sku, int Quantity, Money UnitPrice, int WeightGrams)
{
    public Money Total => UnitPrice.Times(Quantity);
}

public sealed record StatusChange(OrderStatus From, OrderStatus To, DateTimeOffset At, string? Note);

public sealed class Order
{
    public const int MaxQuantityPerLine = 500;

    private readonly List<OrderLine> _lines = [];
    private readonly List<StatusChange> _history = [];

    public Guid Id { get; }
    public Guid CustomerId { get; }
    public string Currency { get; }
    public DateTimeOffset CreatedAt { get; }
    public OrderStatus Status { get; private set; } = OrderStatus.Draft;
    public Money Discount { get; private set; }
    public IReadOnlyList<OrderLine> Lines => _lines;
    public IReadOnlyList<StatusChange> History => _history;

    public Order(Guid id, Guid customerId, string currency, DateTimeOffset createdAt)
    {
        Id = id;
        CustomerId = customerId;
        Currency = currency;
        CreatedAt = createdAt;
        Discount = Money.Zero(currency);
    }

    public Money Subtotal => _lines.Aggregate(Money.Zero(Currency), (sum, l) => sum.Add(l.Total));
    public Money Total => Subtotal.Subtract(Discount);
    public int TotalWeightGrams => _lines.Sum(l => l.WeightGrams * l.Quantity);

    public void AddLine(string sku, int quantity, Money unitPrice, int weightGrams)
    {
        EnsureDraft();
        if (quantity <= 0) throw new DomainException("quantity", "Quantity must be positive.");
        var index = _lines.FindIndex(l => l.Sku == sku);
        var total = quantity + (index >= 0 ? _lines[index].Quantity : 0);
        if (total > MaxQuantityPerLine)
            throw new DomainException("quantity", $"At most {MaxQuantityPerLine} units of one product.");
        var line = new OrderLine(sku, total, unitPrice, weightGrams);
        if (index >= 0) _lines[index] = line;
        else _lines.Add(line);
    }

    public void ApplyDiscount(Money discount)
    {
        EnsureDraft();
        if (discount.Amount < 0 || discount.Amount > Subtotal.Amount)
            throw new DomainException("discount", "Discount must be between zero and the subtotal.");
        Discount = discount;
    }

    public void MoveTo(OrderStatus next, DateTimeOffset at, string? note = null)
    {
        if (!OrderTransitions.CanMove(Status, next))
            throw new ConflictException($"An order cannot move from {Status} to {next}.");
        if (next == OrderStatus.Placed && _lines.Count == 0)
            throw new ConflictException("An empty order cannot be placed.");
        _history.Add(new StatusChange(Status, next, at, note));
        Status = next;
    }

    private void EnsureDraft()
    {
        if (Status != OrderStatus.Draft) throw new ConflictException("Only a draft order can be changed.");
    }
}
