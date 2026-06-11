using MassTransit;

namespace LojasEvent;

[EntityName("makebe.loja.vitrine")]
public sealed class LojaVitrinePublicadaEvent
{
    public string Tipo { get; set; } = string.Empty;
    public IEnumerable<LojaVitrineEventItemContract> Lojas { get; set; } = Enumerable.Empty<LojaVitrineEventItemContract>();
    public DateTime DataEvento { get; set; } = DateTime.UtcNow;
}
