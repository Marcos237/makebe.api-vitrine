using api.makebe.vitrine.Application.Interfaces;
using api.makebe.vitrine.Infrastructure.Messaging.Configurations;
using Microsoft.Extensions.Options;

namespace api.makebe.vitrine.Infrastructure.Messaging.Services;

public sealed class LojaVitrineConsumerHealthProvider : ILojaVitrineConsumerHealthProvider
{
    private readonly RabbitMqSettings _settings;

    public LojaVitrineConsumerHealthProvider(IOptions<RabbitMqSettings> settings)
    {
        _settings = settings.Value;
    }

    public string QueueName => _settings.QueueName;
    public bool Configured => !string.IsNullOrWhiteSpace(_settings.QueueName);
}
