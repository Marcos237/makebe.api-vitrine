using api.makebe.vitrine.Application.DTOs;

namespace api.makebe.vitrine.Application.Interfaces;

public interface IContatoVitrineAppService
{
    Task<List<ContatoVitrineDto>> ListarContatosAsync(CancellationToken cancellationToken = default);
}
