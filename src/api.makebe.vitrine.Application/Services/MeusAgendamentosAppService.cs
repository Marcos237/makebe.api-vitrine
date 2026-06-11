using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;

namespace api.makebe.vitrine.Application.Services;

public sealed class MeusAgendamentosAppService : IMeusAgendamentosAppService
{
    private readonly IMeusAgendamentosEventPublisher _meusAgendamentosEventPublisher;

    public MeusAgendamentosAppService(IMeusAgendamentosEventPublisher meusAgendamentosEventPublisher)
    {
        _meusAgendamentosEventPublisher = meusAgendamentosEventPublisher;
    }

    public async Task<PaginacaoDto<MeuAgendamentoDto>> PublishMeusAgendamentosAsync(MeusAgendamentosRequestDto request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var dataEvento = DateTime.UtcNow;

        return await _meusAgendamentosEventPublisher.PublishMeusAgendamentosAsync(
            request.UsuarioId,
            request.PaginaAtual,
            request.QuantidadePagina,
            dataEvento,
            cancellationToken);
    }
}
