using api.makebe.vitrine.Domain.Entities;

namespace api.makebe.vitrine.Domain.Repositories;

public interface IServicosVitrineRepository
{
    Task<IReadOnlyCollection<ServicosVitrine>> GetAllActiveAsync(CancellationToken cancellationToken = default);
}
