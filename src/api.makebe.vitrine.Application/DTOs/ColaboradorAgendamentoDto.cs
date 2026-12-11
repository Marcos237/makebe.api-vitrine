namespace api.makebe.vitrine.Application.DTOs;

public sealed class ColaboradorAgendamentoDto
{
    public int Id { get; set; }
    public bool IsBloqueadoHoje { get; set; }
    public string? AgendaAbertaInicio { get; set; }
    public string? AgendaAbertaFim { get; set; }
    public string? AgendaBloqueadaInicio { get; set; }
    public string? AgendaBloqueadaFim { get; set; }
    public string? UsuarioId { get; set; }
    public string? DataInicioAgendamento { get; set; }
    public string? DataTerminoAgendamento { get; set; }
    public int IdAgendaSemanaInicio { get; set; }
    public int IdAgendaSemanaFim { get; set; }
    public IEnumerable<string> DiaBloqueado { get; set; } = Enumerable.Empty<string>();
    public IEnumerable<AgendamentoDTO> Agendamentos { get; set; } = Enumerable.Empty<AgendamentoDTO>();
    public IEnumerable<ServicoDTO> Servicos { get; set; } = Enumerable.Empty<ServicoDTO>();
}
