using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;

namespace api.makebe.vitrine.Application.Services;

public sealed class PeriodoDisponivelAgendamentoAppService : IPeriodoDisponivelAgendamentoAppService
{
    private readonly IPeriodoDisponivelAgendamentoEventPublisher _periodoDisponivelAgendamentoEventPublisher;

    public PeriodoDisponivelAgendamentoAppService(IPeriodoDisponivelAgendamentoEventPublisher periodoDisponivelAgendamentoEventPublisher)
    {
        _periodoDisponivelAgendamentoEventPublisher = periodoDisponivelAgendamentoEventPublisher;
    }

    public async Task<IEnumerable<PeriodoDisponivelAgendamentoDto>> PublishPeriodoDisponivelAgendamentoAsync(PeriodoDisponivelAgendamentoRequestDto request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return await _periodoDisponivelAgendamentoEventPublisher.PublishPeriodoDisponivelAgendamentoAsync(
            request.CodigoServico,
            request.CodigoColaboradorId,
            request.DataEscolhida,
            DateTime.UtcNow,
            cancellationToken);
    }
}
