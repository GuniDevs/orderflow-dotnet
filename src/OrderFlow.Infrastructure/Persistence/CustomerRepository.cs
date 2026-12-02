using OrderFlow.Application.Abstractions;
using OrderFlow.Domain.Customers;

namespace OrderFlow.Infrastructure.Persistence;

public sealed class CustomerRepository(Database db) : ICustomerRepository
{
    public Task<Customer?> FindAsync(Guid id, CancellationToken ct = default) =>
        OneAsync("SELECT id, email, name, tier FROM customers WHERE id = $v", id.ToString(), ct);

    public Task<Customer?> FindByEmailAsync(string email, CancellationToken ct = default) =>
        OneAsync("SELECT id, email, name, tier FROM customers WHERE email = $v", email, ct);

    public Task SaveAsync(Customer customer, CancellationToken ct = default) =>
        db.ExecuteAsync("INSERT OR REPLACE INTO customers VALUES ($id, $email, $name, $tier)", ct,
            ("$id", customer.Id.ToString()), ("$email", customer.Email), ("$name", customer.Name), ("$tier", (int)customer.Tier));

    private async Task<Customer?> OneAsync(string sql, string value, CancellationToken ct) =>
        (await db.QueryAsync(sql,
            r => new Customer(Guid.Parse(r.GetString(0)), r.GetString(1), r.GetString(2), (LoyaltyTier)r.GetInt32(3)),
            ct, ("$v", value))).FirstOrDefault();
}
