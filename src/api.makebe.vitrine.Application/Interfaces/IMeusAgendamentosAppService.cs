using api.makebe.vitrine.Application.DTOs;

namespace api.makebe.vitrine.Application.Interfaces;

public interface IMeusAgendamentosAppService
{
    Task<PaginacaoDto<MeuAgendamentoDto>> PublishMeusAgendamentosAsync(MeusAgendamentosRequestDto request, CancellationToken cancellationToken = default);
}
