using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;

namespace api.makebe.vitrine.Application.Services;

public sealed class ColaboradorAgendamentoAppService : IColaboradorAgendamentoAppService
{
    private readonly IColaboradorAgendamentoEventPublisher _colaboradorAgendamentoEventPublisher;

    public ColaboradorAgendamentoAppService(IColaboradorAgendamentoEventPublisher colaboradorAgendamentoEventPublisher)
    {
        _colaboradorAgendamentoEventPublisher = colaboradorAgendamentoEventPublisher;
    }

    public async Task<IEnumerable<ColaboradorAgendamentoDto>> PublishColaboradorAgendamentoAsync(ColaboradorAgendamentoRequestDto request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var dataEvento = DateTime.UtcNow;

        return await _colaboradorAgendamentoEventPublisher.PublishColaboradorAgendamentoAsync(request.ColaboradorId, dataEvento, cancellationToken);
    }
}
