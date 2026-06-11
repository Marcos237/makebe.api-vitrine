using api.makebe.vitrine.Application.DTOs;

namespace api.makebe.vitrine.Application.Interfaces;

public interface ILojaEnderecoEventPublisher
{
    Task<IEnumerable<LojaEnderecoDto>> PublishLojasEnderecoAsync(int id, DateTime dataEvento, CancellationToken cancellationToken = default);
}
