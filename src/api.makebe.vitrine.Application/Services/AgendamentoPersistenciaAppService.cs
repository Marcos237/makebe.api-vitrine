using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;

namespace api.makebe.vitrine.Application.Services;

public sealed class AgendamentoPersistenciaAppService : IAgendamentoPersistenciaAppService
{
    private readonly IAgendamentoPersistenciaEventPublisher _agendamentoPersistenciaEventPublisher;

    public AgendamentoPersistenciaAppService(IAgendamentoPersistenciaEventPublisher agendamentoPersistenciaEventPublisher)
    {
        _agendamentoPersistenciaEventPublisher = agendamentoPersistenciaEventPublisher;
    }

    public async Task<AgendamentoPersistenciaResultDto> PublishAgendamentoPersistenciaAsync(AgendamentoPersistenciaRequestDto request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return await _agendamentoPersistenciaEventPublisher.PublishAgendamentoPersistenciaAsync(
            request.IdServico,
            request.IdColaborador,
            request.IdUsuario,
            request.DataInicioAgendamento,
            DateTime.UtcNow,
            cancellationToken);
    }
}
