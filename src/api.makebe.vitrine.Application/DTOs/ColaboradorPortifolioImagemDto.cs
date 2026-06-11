namespace api.makebe.vitrine.Application.DTOs;

public sealed class ColaboradorPortifolioImagemDto
{
    public string? NomeImagem { get; set; }
    public string? UrlImagem { get; set; }
    public string? TituloImagem { get; set; }
    public int ColaboradorId { get; set; }
    public string? UsuarioId { get; set; }
    public string? NomeColaborador { get; set; }
    public string? Telefone { get; set; }
    public string? Email { get; set; }
    public string? Texto { get; set; }
    public bool IsAgendaVisible { get; set; }
    public IEnumerable<AgendamentoDTO> Agendamentos { get; set; } = Enumerable.Empty<AgendamentoDTO>(); 
}
