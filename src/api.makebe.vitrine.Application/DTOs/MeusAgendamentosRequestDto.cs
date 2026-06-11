namespace api.makebe.vitrine.Application.DTOs;

public sealed class MeusAgendamentosRequestDto
{
    public string UsuarioId { get; init; } = string.Empty;
    public int PaginaAtual { get; init; } = 1;
    public int QuantidadePagina { get; init; } = 10;
}
