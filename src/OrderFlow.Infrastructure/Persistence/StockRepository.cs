using Microsoft.Data.Sqlite;
using OrderFlow.Application.Abstractions;
using OrderFlow.Domain.Inventory;

namespace OrderFlow.Infrastructure.Persistence;

public sealed class StockRepository(Database db) : IStockRepository
{
    private const string Select = "SELECT sku, on_hand, reorder_level, reserved FROM stock";

    public async Task<StockItem?> FindAsync(string sku, CancellationToken ct = default) =>
        (await db.QueryAsync($"{Select} WHERE sku = $sku", Map, ct, ("$sku", sku))).FirstOrDefault();

    public Task<IReadOnlyList<StockItem>> AllAsync(CancellationToken ct = default) => db.QueryAsync(Select, Map, ct);

    public Task SaveAsync(StockItem item, CancellationToken ct = default) =>
        db.ExecuteAsync("INSERT OR REPLACE INTO stock VALUES ($sku, $on, $reserved, $level)", ct,
            ("$sku", item.Sku), ("$on", item.OnHand), ("$reserved", item.Reserved), ("$level", item.ReorderLevel));

    private static StockItem Map(SqliteDataReader r) => new(r.GetString(0), r.GetInt32(1), r.GetInt32(2), r.GetInt32(3));
}
