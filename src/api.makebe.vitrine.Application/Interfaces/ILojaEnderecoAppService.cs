using api.makebe.vitrine.Application.DTOs;

namespace api.makebe.vitrine.Application.Interfaces;

public interface ILojaEnderecoAppService
{
    Task<IEnumerable<LojaEnderecoDto>> PublishLojasEnderecoAsync(LojaEnderecoRequestDto request, CancellationToken cancellationToken = default);
}
