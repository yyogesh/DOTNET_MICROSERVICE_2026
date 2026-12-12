using Catalog.API.Data;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Products.CreateProduct;

public sealed record CreateProductCommand(
    string Name,
    string Description,
    Guid CategoryId,
    decimal Price,
    string? ImageUrl);

// Id is null when the category does not exist.
public sealed record CreateProductResult(Guid? Id);

public static class CreateProductHandler
{
    // Item 1 goes back to the caller of InvokeAsync. Item 2 is a cascading event:
    // Wolverine sends it after this method finishes. Null means "no event".
    public static async Task<(CreateProductResult, ProductCreated?)> Handle(
        CreateProductCommand command, CatalogDbContext db, CancellationToken ct)
    {
        var categoryExists = await db.Categories
            .AnyAsync(c => c.Id == command.CategoryId, ct);
        if (!categoryExists)
        {
            return (new CreateProductResult(null), null);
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

        return (
            new CreateProductResult(product.Id),
            new ProductCreated(product.Id, product.Name, product.Price));
    }
}