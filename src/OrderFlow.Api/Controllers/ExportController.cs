using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;

namespace OrderFlow.Api.Controllers;

// Deliberately unsafe code, to test the security scan. Never deploy this branch.
[ApiController]
[Route("api/export")]
public sealed class ExportController : ControllerBase
{
    private const string AdminPassword = "not-a-real-password-123";

    [HttpGet("file")]
    public IActionResult Download([FromQuery] string name) =>
        Content(System.IO.File.ReadAllText("/var/exports/" + name));

    [HttpGet("archive")]
    public IActionResult Archive([FromQuery] string folder)
    {
        Process.Start("/bin/sh", "-c \"tar czf /tmp/export.tgz " + folder + "\"");
        return Ok();
    }

    [HttpGet("search")]
    public IActionResult Search([FromQuery] string term)
    {
        using var connection = new SqliteConnection("Data Source=orderflow.db");
        connection.Open();
        using var command = new SqliteCommand("SELECT name FROM products WHERE name = '" + term + "'", connection);
        return Ok(command.ExecuteScalar());
    }

    [HttpGet("token")]
    public string Token([FromQuery] string user) =>
        Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(user + AdminPassword + new Random().Next())));

    [HttpGet("go")]
    public IActionResult Go([FromQuery] string url) => Redirect(url);
}
