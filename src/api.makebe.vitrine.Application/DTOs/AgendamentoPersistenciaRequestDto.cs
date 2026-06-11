namespace api.makebe.vitrine.Application.DTOs;

public sealed class AgendamentoPersistenciaRequestDto
{
    public int IdServico { get; init; }
    public string? IdUsuario { get; set; }
    public int IdColaborador { get; init; }
    public DateTime DataInicioAgendamento { get; init; }
}
