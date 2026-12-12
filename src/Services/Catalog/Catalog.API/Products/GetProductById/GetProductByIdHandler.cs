using Catalog.API.Data;

using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Products.GetProductById;

public sealed record GetProductByIdQuery(Guid Id);

// Product is null when no product has the requested id.
public sealed record GetProductByIdResult(Product? Product);

public static class GetProductByIdHandler
{
    public static async Task<GetProductByIdResult> Handle(GetProductByIdQuery query,
    CatalogDbContext db, CancellationToken ct)
    {
        var product = await db.Products
        .AsNoTracking()
        .Include(p => p.Category)
        .FirstOrDefaultAsync(p => p.Id == query.Id, ct);

        return new GetProductByIdResult(product);
    }
    
}