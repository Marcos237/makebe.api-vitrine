using api.makebe.vitrine.Domain.Entities;

namespace api.makebe.vitrine.Domain.Repositories;

public interface ILojaVitrineRepository
{
    Task UpsertRangeAsync(IEnumerable<LojaVitrine> lojas, CancellationToken cancellationToken = default);
    Task<IEnumerable<LojaVitrine>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
}
