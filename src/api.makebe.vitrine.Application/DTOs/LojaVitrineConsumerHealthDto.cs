namespace api.makebe.vitrine.Application.DTOs;

public sealed class LojaVitrineConsumerHealthDto
{
    public string QueueName { get; init; } = string.Empty;
    public bool Configured { get; init; }
    public int PersistedItems { get; init; }
    public DateTime CheckedAt { get; init; }
}
