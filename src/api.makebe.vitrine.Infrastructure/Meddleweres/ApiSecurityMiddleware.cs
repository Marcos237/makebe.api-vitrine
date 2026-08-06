using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Api.makebe.vitrine.Middleware;

public sealed class ApiSecurityMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ApiSecurityOptions _options;
    private readonly ILogger<ApiSecurityMiddleware> _logger;
    private static readonly string[] SessionSegments = ["session", "sessao"];
    private static readonly string[] VitrineSegments = ["vitrine"];

    public ApiSecurityMiddleware(
        RequestDelegate next,
        IOptions<ApiSecurityOptions> options,
        ILogger<ApiSecurityMiddleware> logger)
    {
        _next = next;
        _options = options.Value;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!_options.Enabled)
        {
            await _next(context);
            return;
        }

        var expectedApiKey = ResolveExpectedApiKey(context.Request.Path);

        if (string.IsNullOrWhiteSpace(_options.HeaderName) || string.IsNullOrWhiteSpace(expectedApiKey))
        {
            _logger.LogError(
                "ApiSecurity config invalida. HeaderName: {HeaderName}, Path: {Path}",
                _options.HeaderName,
                context.Request.Path.Value);

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new
            {
                message = "ApiSecurity configuration is invalid."
            });
            return;
        }

        var hasHeader = context.Request.Headers.TryGetValue(_options.HeaderName, out var headerValue);
        var receivedApiKey = headerValue.ToString();

        _logger.LogInformation(
            "ApiSecurity request. Path: {Path}, HeaderName: {HeaderName}, HasHeader: {HasHeader}, ReceivedPrefix: {ReceivedPrefix}, ExpectedPrefix: {ExpectedPrefix}",
            context.Request.Path.Value,
            _options.HeaderName,
            hasHeader,
            Mask(receivedApiKey),
            Mask(expectedApiKey));

        if (!hasHeader || !string.Equals(receivedApiKey, expectedApiKey, StringComparison.Ordinal))
        {
            _logger.LogWarning(
                "ApiSecurity invalido. Path: {Path}, HeaderName: {HeaderName}, HasHeader: {HasHeader}, ReceivedPrefix: {ReceivedPrefix}, ExpectedPrefix: {ExpectedPrefix}",
                context.Request.Path.Value,
                _options.HeaderName,
                hasHeader,
                Mask(receivedApiKey),
                Mask(expectedApiKey));

            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                message = "ApiSecurity header is invalid."
            });
            return;
        }

        await _next(context);
    }

    private string ResolveExpectedApiKey(PathString requestPath)
    {
        var path = requestPath.Value ?? string.Empty;

        if (SessionSegments.Any(segment => path.Contains(segment, StringComparison.OrdinalIgnoreCase)))
        {
            return _options.SessionApiKey;
        }

        if (VitrineSegments.Any(segment => path.Contains(segment, StringComparison.OrdinalIgnoreCase)))
        {
            return _options.ApiKey;
        }

        return _options.ApiKey;
    }

    private static string Mask(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "<empty>";
        }

        return value.Length <= 8 ? value : value[..8];
    }
}