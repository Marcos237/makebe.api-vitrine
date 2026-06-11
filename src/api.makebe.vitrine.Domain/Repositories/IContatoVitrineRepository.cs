using api.makebe.vitrine.Domain.Entities;

namespace api.makebe.vitrine.Domain.Repositories;

public interface IContatoVitrineRepository
{
    Task<List<ContatoVitrine>> ListarContatosAsync(CancellationToken cancellationToken = default);
}
