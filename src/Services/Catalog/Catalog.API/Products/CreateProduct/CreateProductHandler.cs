using Catalog.API.Data;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Products.CreateProduct;

public sealed record CreateProductCommand(
    string Name,
    string Description,
    Guid CategoryId,
    decimal Price,
    string? ImageUrl);

public sealed record CreateProductResult(Guid Id);

public static class CreateProductHandler
{
    // Returns null when the category does not exist.
    public static async Task<CreateProductResult?> Handle(
        CreateProductCommand command, CatalogDbContext db, CancellationToken ct)
    {
        var categoryExists = await db.Categories
            .AnyAsync(c => c.Id == command.CategoryId, ct);
        if (!categoryExists)
        {
            return null;
        }

        var product = new Product
        {
            Id = Guid.CreateVersion7(),
            Name = command.Name,
            Description = command.Description,
            CategoryId = command.CategoryId,
            Price = command.Price,
            ImageUrl = command.ImageUrl
        };

        db.Products.Add(product);
        await db.SaveChangesAsync(ct);

        return new CreateProductResult(product.Id);
    }
}