using api.makebe.vitrine.Domain.Entities;
using api.makebe.vitrine.Domain.Repositories;

namespace api.makebe.vitrine.Infrastructure.Repositories;

public sealed class InMemoryCatalogItemRepository : ICatalogItemRepository
{
    private static readonly IReadOnlyCollection<CatalogItem> Items =
    [
        new CatalogItem(Guid.Parse("11111111-1111-1111-1111-111111111111"), "Banner Home", 199.90m),
        new CatalogItem(Guid.Parse("22222222-2222-2222-2222-222222222222"), "Landing Page Institucional", 899.00m),
        new CatalogItem(Guid.Parse("33333333-3333-3333-3333-333333333333"), "Kit de Midias Sociais", 349.50m)
    ];

    public Task<IReadOnlyCollection<CatalogItem>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(Items);
}
