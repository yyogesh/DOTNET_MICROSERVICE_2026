using Catalog.API.Data;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Products.UpdateProduct;

public sealed record UpdateProductCommand(
    Guid Id,
    string Name,
    string Description,
    Guid CategoryId,
    decimal Price,
    string? ImageUrl);

public enum UpdateProductOutcome { Updated, ProductNotFound, CategoryNotFound }

public sealed record UpdateProductResult(UpdateProductOutcome Outcome);

public static class UpdateProductHandler
{
    public static async Task<UpdateProductResult> Handle(
        UpdateProductCommand command, CatalogDbContext db, CancellationToken ct)
    {
        var product = await db.Products.FindAsync([command.Id], ct);
        if (product is null)
        {
            return new(UpdateProductOutcome.ProductNotFound);
        }

        if (product.CategoryId != command.CategoryId &&
            !await db.Categories.AnyAsync(c => c.Id == command.CategoryId, ct))
        {
            return new(UpdateProductOutcome.CategoryNotFound);
        }

        product.Name = command.Name;
        product.Description = command.Description;
        product.CategoryId = command.CategoryId;
        product.Price = command.Price;
        product.ImageUrl = command.ImageUrl;

        await db.SaveChangesAsync(ct);
        return new(UpdateProductOutcome.Updated);
    }
}