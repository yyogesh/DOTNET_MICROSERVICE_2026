namespace Catalog.API.Products;

public sealed class Category
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public List<Product> Products { get; set; } = [];
}