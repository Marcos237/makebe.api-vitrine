using api.makebe.vitrine.Application.DTOs;

namespace api.makebe.vitrine.Application.Interfaces;

public interface IAgendamentoPersistenciaAppService
{
    Task<AgendamentoPersistenciaResultDto> PublishAgendamentoPersistenciaAsync(AgendamentoPersistenciaRequestDto request, CancellationToken cancellationToken = default);
}
