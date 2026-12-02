using OrderFlow.Application.Abstractions;
using OrderFlow.Domain.Orders;

namespace OrderFlow.Application.Services;

public sealed record TopProduct(string Sku, int Units);
public sealed record ReorderItem(string Sku, int Available, int ReorderLevel);
public sealed record SalesReport(int Orders, decimal Revenue, decimal AverageOrder,
    IReadOnlyDictionary<string, int> ByStatus, IReadOnlyList<TopProduct> TopProducts);

public sealed class ReportService(IOrderRepository orders, IStockRepository stock)
{
    public async Task<SalesReport> SalesAsync(DateTimeOffset from, DateTimeOffset to, CancellationToken ct = default)
    {
        var inRange = (await orders.AllAsync(ct)).Where(o => o.CreatedAt >= from && o.CreatedAt < to).ToList();
        var earned = inRange.Where(o => o.Status is OrderStatus.Paid or OrderStatus.Shipped or OrderStatus.Delivered).ToList();
        var revenue = earned.Sum(o => o.Total.Amount);
        var top = earned.SelectMany(o => o.Lines)
            .GroupBy(l => l.Sku)
            .Select(g => new TopProduct(g.Key, g.Sum(l => l.Quantity)))
            .OrderByDescending(p => p.Units).ThenBy(p => p.Sku)
            .Take(5).ToList();
        return new SalesReport(
            inRange.Count,
            revenue,
            earned.Count == 0 ? 0m : Math.Round(revenue / earned.Count, 2),
            inRange.GroupBy(o => o.Status.ToString()).ToDictionary(g => g.Key, g => g.Count()),
            top);
    }

    public async Task<IReadOnlyList<ReorderItem>> ReorderListAsync(CancellationToken ct = default) =>
        (await stock.AllAsync(ct))
            .Where(s => s.NeedsReorder)
            .OrderBy(s => s.Available)
            .Select(s => new ReorderItem(s.Sku, s.Available, s.ReorderLevel))
            .ToList();
}
