namespace api.makebe.vitrine.Application.DTOs;

public sealed class CatalogItemDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal Price { get; init; }
}
