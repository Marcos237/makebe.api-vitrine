namespace api.makebe.vitrine.Application.DTOs;

public sealed class PeriodoDisponivelAgendamentoDto
{
    public DateTime Inicio { get; set; }
    public DateTime Fim { get; set; }
    public bool IsAgendado { get; set; }
}
