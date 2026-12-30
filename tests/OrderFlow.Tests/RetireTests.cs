using OrderFlow.Application.Contracts;
using OrderFlow.Domain.Common;
using Xunit;

namespace OrderFlow.Tests;

public class RetireTests : IClassFixture<Fixture>
{
    private readonly Fixture _f;

    public RetireTests(Fixture fixture) => _f = fixture;

    [Fact]
    public async Task A_retired_product_cannot_be_ordered()
    {
        await _f.AddProductAsync("OLD-1", 10m);
        var customer = await _f.Catalog.RegisterCustomerAsync(new NewCustomer("retire@example.test", "Buyer"));

        Assert.False((await _f.Catalog.RetireAsync("old-1")).Active);

        await Assert.ThrowsAsync<ConflictException>(
            () => _f.Orders.PlaceAsync(new NewOrder(customer.Id, [new NewOrderLine("OLD-1", 1)], null)));
    }

    [Fact]
    public async Task Retiring_an_unknown_product_is_refused() =>
        await Assert.ThrowsAsync<NotFoundException>(() => _f.Catalog.RetireAsync("MISSING-1"));
}
