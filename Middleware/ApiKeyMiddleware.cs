namespace BarrelMonkey.Api.Middleware;

public sealed class ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration, ILogger<ApiKeyMiddleware> logger)
{
    private const string HeaderName = "X-Api-Key";

    public async Task InvokeAsync(HttpContext context)
    {
        if (IsPublicEndpoint(context.Request.Path))
        {
            await next(context);
            return;
        }

        var configuredKey = configuration["ApiKey"];
        if (string.IsNullOrWhiteSpace(configuredKey))
        {
            logger.LogWarning("API key authentication is disabled because ApiKey is not configured");
            await next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(HeaderName, out var submittedKey) || submittedKey != configuredKey)
        {
            logger.LogWarning("Rejected unauthorized request to {Path}", context.Request.Path);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = $"Missing or invalid {HeaderName} header" });
            return;
        }

        await next(context);
    }

    private static bool IsPublicEndpoint(PathString path)
    {
        return path.StartsWithSegments("/health")
            || path.StartsWithSegments("/openapi.json")
            || path.StartsWithSegments("/swagger");
    }
}
