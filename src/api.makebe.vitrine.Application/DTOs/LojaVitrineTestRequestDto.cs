namespace api.makebe.vitrine.Application.DTOs;

public sealed class LojaVitrineTestRequestDto
{
    public string? Tipo { get; init; }
    public IReadOnlyCollection<LojaVitrineEventItemDto> Lojas { get; } = Array.Empty<LojaVitrineEventItemDto>();
}
