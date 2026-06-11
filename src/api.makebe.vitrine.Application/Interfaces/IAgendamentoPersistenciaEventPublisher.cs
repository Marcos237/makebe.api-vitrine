using api.makebe.vitrine.Application.DTOs;

namespace api.makebe.vitrine.Application.Interfaces;

public interface IAgendamentoPersistenciaEventPublisher
{
    Task<AgendamentoPersistenciaResultDto> PublishAgendamentoPersistenciaAsync(int idServico, int idColaborador, string? idUsuario,
        DateTime dataInicioAgendamento, DateTime dataEvento, CancellationToken cancellationToken = default);
}
