using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;

namespace api.makebe.vitrine.Application.Services;

public sealed class ColaboradorProfissionalAppService : IColaboradorProfissionalAppService
{
    private readonly IColaboradorProfissionalEventPublisher _colaboradorProfissionalEventPublisher;

    public ColaboradorProfissionalAppService(IColaboradorProfissionalEventPublisher colaboradorProfissionalEventPublisher)
    {
        _colaboradorProfissionalEventPublisher = colaboradorProfissionalEventPublisher;
    }

    public async Task<IEnumerable<ColaboradorProfissionalDto>> PublishColaboradoresProfissionaisAsync(ColaboradorProfissionalRequestDto request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var dataEvento = DateTime.UtcNow;

        return await _colaboradorProfissionalEventPublisher.PublishColaboradoresProfissionaisAsync(request.LojaId, dataEvento, cancellationToken);
    }
}
