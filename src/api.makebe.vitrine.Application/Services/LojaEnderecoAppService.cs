using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;

namespace api.makebe.vitrine.Application.Services;

public sealed class LojaEnderecoAppService : ILojaEnderecoAppService
{
    private readonly ILojaEnderecoEventPublisher _lojaEnderecoEventPublisher;

    public LojaEnderecoAppService(ILojaEnderecoEventPublisher lojaEnderecoEventPublisher)
    {
        _lojaEnderecoEventPublisher = lojaEnderecoEventPublisher;
    }

    public async Task<IEnumerable<LojaEnderecoDto>> PublishLojasEnderecoAsync(LojaEnderecoRequestDto request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var dataEvento = DateTime.UtcNow;

        return await _lojaEnderecoEventPublisher.PublishLojasEnderecoAsync(request.Id, dataEvento, cancellationToken);
    }
}
