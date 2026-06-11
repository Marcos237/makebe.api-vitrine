using api.makebe.vitrine.Domain.Entities;

namespace api.makebe.vitrine.Domain.Repositories;

public interface IItemVitrineRepository
{
    Task<IReadOnlyCollection<ItemVitrine>> GetAllActiveAsync(CancellationToken cancellationToken = default);
}
