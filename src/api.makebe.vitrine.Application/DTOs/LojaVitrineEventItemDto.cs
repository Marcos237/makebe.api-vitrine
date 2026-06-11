namespace api.makebe.vitrine.Application.DTOs;

public sealed class LojaVitrineEventItemDto
{
    public Guid Id { get; init; }
    public string Codigo { get; init; } = string.Empty;
    public string Nome { get; init; } = string.Empty;
    public bool Ativa { get; init; }
}
