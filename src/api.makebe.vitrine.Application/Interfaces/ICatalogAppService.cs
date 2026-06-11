using api.makebe.vitrine.Application.DTOs;

namespace api.makebe.vitrine.Application.Interfaces;

public interface ICatalogAppService
{
    Task<IReadOnlyCollection<CatalogItemDto>> GetCatalogAsync(CancellationToken cancellationToken = default);
}
