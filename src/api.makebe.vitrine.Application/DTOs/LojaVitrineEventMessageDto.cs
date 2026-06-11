namespace api.makebe.vitrine.Application.DTOs;

public sealed class LojaVitrineEventMessageDto
{
    public string Tipo { get; init; } = string.Empty;
    public IReadOnlyCollection<LojaVitrineEventItemDto> Lojas { get; init; } = Array.Empty<LojaVitrineEventItemDto>();
    public DateTime DataEvento { get; init; }
}
