namespace Catalog.API.Products;

// public sealed record Product(
//     Guid Id,
//     string Name,
//     string Description,
//     Guid CategoryId,
//     Category Category,
//     decimal Price,
//     string? ImageUrl);


public sealed class Product
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }

    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}