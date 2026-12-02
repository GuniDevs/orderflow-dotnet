using FluentValidation;
using OrderFlow.Domain.Common;

namespace OrderFlow.Api.Middleware;

public sealed class ErrorMiddleware(RequestDelegate next, ILogger<ErrorMiddleware> log)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException ex)
        {
            await WriteAsync(context, 400, "validation", string.Join(" ", ex.Errors.Select(e => e.ErrorMessage)));
        }
        catch (DomainException ex)
        {
            var status = ex.Code switch { "not_found" => 404, "conflict" => 409, _ => 400 };
            await WriteAsync(context, status, ex.Code, ex.Message);
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Unhandled error");
            await WriteAsync(context, 500, "server_error", "Something went wrong.");
        }
    }

    private static Task WriteAsync(HttpContext context, int status, string code, string message)
    {
        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(new { code, message });
    }
}
