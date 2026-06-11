namespace LojasEvent;

public sealed class LojaVitrineEventItemContract
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public bool Ativa { get; set; }
}
