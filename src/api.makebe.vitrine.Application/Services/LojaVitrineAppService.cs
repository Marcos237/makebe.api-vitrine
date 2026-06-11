using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using api.makebe.vitrine.CrossCutting.Shared.Constants;

namespace api.makebe.vitrine.Application.Services;

public sealed class LojaVitrineAppService : ILojaVitrineAppService
{
    private readonly ILojaVitrineEventPublisher _lojaVitrineEventPublisher;

    public LojaVitrineAppService(ILojaVitrineEventPublisher lojaVitrineEventPublisher)
    {
        _lojaVitrineEventPublisher = lojaVitrineEventPublisher;
    }

    public async Task<IEnumerable<LojaVitrineDto>> PublishLojasVitrineAsync(LojaVitrineTestRequestDto request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var tipo = string.IsNullOrWhiteSpace(request.Tipo) ? LojaConstant.LojaBanner : request.Tipo.Trim();
        var dataEvento = DateTime.UtcNow;

        var response = await  _lojaVitrineEventPublisher.PublishLojasVitrinePublicadasAsync(tipo, dataEvento, cancellationToken);
        return response;
    }
}
