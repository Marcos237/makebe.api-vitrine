namespace api.makebe.vitrine.Domain.Entities;

public sealed class CatalogItem
{
    public CatalogItem(Guid id, string name, decimal price)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("The item id must be informed.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("The item name must be informed.", nameof(name));
        }

        if (price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "The item price cannot be negative.");
        }

        Id = id;
        Name = name.Trim();
        Price = price;
    }

    public Guid Id { get; }
    public string Name { get; }
    public decimal Price { get; }
}
