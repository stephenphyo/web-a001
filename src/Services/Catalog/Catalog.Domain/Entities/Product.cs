namespace Catalog.Domain.Entities;

public class Product
{
    public Guid ProductId { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
}