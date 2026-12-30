using Microsoft.AspNetCore.Mvc;
using OrderFlow.Application.Contracts;
using OrderFlow.Application.Services;

namespace OrderFlow.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class CatalogController(CatalogService catalog) : ControllerBase
{
    [HttpGet("products")]
    public async Task<IActionResult> Search([FromQuery] string? q, [FromQuery] int limit = 25, CancellationToken ct = default) =>
        Ok(await catalog.SearchAsync(q, limit, ct));

    [HttpPost("products")]
    public async Task<IActionResult> Add(NewProduct input, CancellationToken ct)
    {
        var product = await catalog.AddProductAsync(input, ct);
        return Created($"/api/products/{product.Sku}", product);
    }

    [HttpPost("products/{sku}/restock")]
    public async Task<IActionResult> Restock(string sku, [FromQuery] int quantity, CancellationToken ct) =>
        Ok(await catalog.RestockAsync(sku, quantity, ct));

    [HttpPost("products/{sku}/retire")]
    public async Task<IActionResult> Retire(string sku, CancellationToken ct) => Ok(await catalog.RetireAsync(sku, ct));

    [HttpPost("customers")]
    public async Task<IActionResult> Register(NewCustomer input, CancellationToken ct)
    {
        var customer = await catalog.RegisterCustomerAsync(input, ct);
        return Created($"/api/customers/{customer.Id}", customer);
    }
}
