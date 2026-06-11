using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using api.makebe.vitrine.Domain.Repositories;

namespace api.makebe.vitrine.Application.Services;

public sealed class CatalogAppService : ICatalogAppService
{
    private readonly ICatalogItemRepository _catalogItemRepository;

    public CatalogAppService(ICatalogItemRepository catalogItemRepository)
    {
        _catalogItemRepository = catalogItemRepository;
    }

    public async Task<IReadOnlyCollection<CatalogItemDto>> GetCatalogAsync(CancellationToken cancellationToken = default)
    {
        var items = await _catalogItemRepository.GetAllAsync(cancellationToken);

        return items
            .Select(item => new CatalogItemDto
            {
                Id = item.Id,
                Name = item.Name,
                Price = item.Price
            })
            .ToArray();
    }
}
