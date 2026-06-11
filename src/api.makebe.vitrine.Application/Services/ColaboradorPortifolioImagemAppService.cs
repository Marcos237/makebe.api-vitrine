using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;

namespace api.makebe.vitrine.Application.Services;

public sealed class ColaboradorPortifolioImagemAppService : IColaboradorPortifolioImagemAppService
{
    private readonly IColaboradorPortifolioImagemEventPublisher _colaboradorPortifolioImagemEventPublisher;

    public ColaboradorPortifolioImagemAppService(IColaboradorPortifolioImagemEventPublisher colaboradorPortifolioImagemEventPublisher)
    {
        _colaboradorPortifolioImagemEventPublisher = colaboradorPortifolioImagemEventPublisher;
    }

    public async Task<IEnumerable<ColaboradorPortifolioImagemDto>> PublishColaboradorPortifolioImagemAsync(ColaboradorPortifolioImagemRequestDto request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var dataEvento = DateTime.UtcNow;

        return await _colaboradorPortifolioImagemEventPublisher.PublishColaboradorPortifolioImagemAsync(request.Id, dataEvento, cancellationToken);
    }
}
