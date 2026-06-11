using api.makebe.vitrine.Domain.Entities;

namespace api.makebe.vitrine.Domain.Repositories;

public interface ICatalogItemRepository
{
    Task<IReadOnlyCollection<CatalogItem>> GetAllAsync(CancellationToken cancellationToken = default);
}
