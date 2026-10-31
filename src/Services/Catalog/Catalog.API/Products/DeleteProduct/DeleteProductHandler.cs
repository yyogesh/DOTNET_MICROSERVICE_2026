using Catalog.API.Data;

using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Products.DeleteProduct;

public sealed record DeleteProductCommand(Guid Id);

public sealed record DeleteProductResult(bool Found);

public static class DeleteProductHandler
{
    public static async Task<DeleteProductResult> Handle(
        DeleteProductCommand command, CatalogDbContext db, CancellationToken ct)
    {
        var deleted = await db.Products
            .Where(p => p.Id == command.Id)
            .ExecuteDeleteAsync(ct);

        return new DeleteProductResult(deleted > 0);
    }
}