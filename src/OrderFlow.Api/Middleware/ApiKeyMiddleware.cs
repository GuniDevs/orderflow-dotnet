using System.Security.Cryptography;
using System.Text;

namespace OrderFlow.Api.Middleware;

/// <summary>Every /api call needs the key from configuration (ApiKey). With no key configured, all are refused.</summary>
public sealed class ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            var expected = configuration["ApiKey"];
            var given = context.Request.Headers["X-Api-Key"].ToString();
            if (string.IsNullOrEmpty(expected) ||
                !CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(given)))
            {
                context.Response.StatusCode = 401;
                return;
            }
        }
        await next(context);
    }
}
