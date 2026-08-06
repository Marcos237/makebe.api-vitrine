using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Api.makebe.vitrine.Middleware;

public sealed class ApiSecurityMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ApiSecurityOptions _options;

    public ApiSecurityMiddleware(RequestDelegate next, IOptions<ApiSecurityOptions> options)
    {
        _next = next;
        _options = options.Value;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!_options.Enabled)
        {
            await _next(context);
            return;
        }

        if (string.IsNullOrWhiteSpace(_options.HeaderName) || string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new
            {
                message = "ApiSecurity configuration is invalid."
            });
            return;
        }

        if (!context.Request.Headers.TryGetValue(_options.HeaderName, out var headerValue) ||
            !string.Equals(headerValue.ToString(), _options.ApiKey, StringComparison.Ordinal))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                message = "ApiSecurity header is invalid."
            });
            return;
        }

        await _next(context);
    }
}
