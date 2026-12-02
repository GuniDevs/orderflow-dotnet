using Microsoft.AspNetCore.Mvc;
using OrderFlow.Application.Services;

namespace OrderFlow.Api.Controllers;

[ApiController]
[Route("api/reports")]
public sealed class ReportsController(ReportService reports) : ControllerBase
{
    [HttpGet("sales")]
    public async Task<IActionResult> Sales([FromQuery] DateTimeOffset from, [FromQuery] DateTimeOffset to, CancellationToken ct) =>
        Ok(await reports.SalesAsync(from, to, ct));

    [HttpGet("reorder")]
    public async Task<IActionResult> Reorder(CancellationToken ct) => Ok(await reports.ReorderListAsync(ct));
}
