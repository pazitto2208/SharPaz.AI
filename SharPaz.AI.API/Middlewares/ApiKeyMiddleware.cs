namespace SharPaz.AI.API.Middlewares;

public class ApiKeyMiddleware
{
    private const string ApiKeyHeaderName = "x-api-key";

    private readonly RequestDelegate _next;

    public ApiKeyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IConfiguration configuration)
    {
        var expectedApiKey = configuration["Security:ApiKey"];

        if (string.IsNullOrWhiteSpace(expectedApiKey))
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsync("API key is not configured on the server.", context.RequestAborted);
            return;
        }

        if (!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var providedApiKey) ||
            !string.Equals(expectedApiKey, providedApiKey, StringComparison.Ordinal))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Invalid or missing API key.", context.RequestAborted);
            return;
        }

        await _next(context);
    }
}
