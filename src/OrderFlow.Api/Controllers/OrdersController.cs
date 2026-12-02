using Microsoft.AspNetCore.Mvc;
using OrderFlow.Application.Contracts;
using OrderFlow.Application.Services;

namespace OrderFlow.Api.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController(OrderService orders) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Place(NewOrder input, CancellationToken ct)
    {
        var order = await orders.PlaceAsync(input, ct);
        return Created($"/api/orders/{order.Id}", order);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) => Ok(await orders.GetAsync(id, ct));

    [HttpPost("{id:guid}/pay")]
    public async Task<IActionResult> Pay(Guid id, CancellationToken ct) => Ok(await orders.PayAsync(id, ct));

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, [FromQuery] string? reason, CancellationToken ct) =>
        Ok(await orders.CancelAsync(id, reason, ct));

    [HttpPost("{id:guid}/ship")]
    public async Task<IActionResult> Ship(Guid id, ShipRequest request, CancellationToken ct) =>
        Ok(await orders.ShipAsync(id, request.Zone, ct));
}
