using api.makebe.vitrine.CrossCutting.Shared.Helpers;
using Microsoft.Extensions.Configuration;

namespace api.makebe.vitrine.Infrastructure.Messaging.Configurations;

public sealed class RabbitMqSettings
{
    public const string SectionName = "RabbitMq";

    public string Host { get; init; } = ConfigHelper.GetValue("rabbitMqHost") ?? string.Empty;
    public string VirtualHost { get; init; } = "/";
    public string Username { get; init; } = ConfigHelper.GetValue("rabbitMqUser") ?? string.Empty;
    public string Password { get; init; } = ConfigHelper.GetValue("rabbitMqPass") ?? string.Empty;
    public string QueueName { get; init; } = "makebe.loja.vitrine";

    public static RabbitMqSettings FromConfiguration(IConfiguration configuration)
    {
        var sectionHost = ConfigHelper.GetValue("rabbitMqHost") ?? string.Empty;
        var host = !string.IsNullOrWhiteSpace(sectionHost)
            ? sectionHost
            : GetConfigValue("rabbitMqHost");

        var sectionVirtualHost = GetConfigValue($"{SectionName}:VirtualHost");
        var virtualHost = !string.IsNullOrWhiteSpace(sectionVirtualHost)
            ? sectionVirtualHost
            : GetConfigValue("rabbitMqVirtualHost");

        if (Uri.TryCreate(host, UriKind.Absolute, out var rabbitMqUri))
        {
            host = rabbitMqUri.Host;

            if (rabbitMqUri.Port > 0 && rabbitMqUri.Port != 5672)
            {
                host = $"{host}:{rabbitMqUri.Port}";
            }

            if (!string.IsNullOrWhiteSpace(rabbitMqUri.AbsolutePath) &&
                rabbitMqUri.AbsolutePath != "/")
            {
                virtualHost = rabbitMqUri.AbsolutePath;
            }
        }

        var response = new RabbitMqSettings();
        return response;

    }

    private static string? GetConfigValue(string key)
    {
        var value = ConfigHelper.GetValue(key);
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
