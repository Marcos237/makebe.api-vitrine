namespace api.makebe.vitrine.Application.Interfaces;

public interface ILojaVitrineConsumerHealthProvider
{
    string QueueName { get; }
    bool Configured { get; }
}
