using Catalog.API.Data;

using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Products.GetProducts;

public sealed record GetProductsQuery(string? Category, string? Search);

public sealed record GetProductsResult(IReadOnlyList<Product> Products);

public static class GetProductsHandler
{
    public static async Task<GetProductsResult> Handle(
        GetProductsQuery query, CatalogDbContext db, CancellationToken ct)
    {
        IQueryable<Product> products = db.Products
            .AsNoTracking()
            .Include(p => p.Category);

        if (!string.IsNullOrWhiteSpace(query.Category))
        {
            products = products.Where(p => p.Category.Name == query.Category);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            products = products.Where(p => p.Name.Contains(query.Search));
        }

        var list = await products.OrderBy(p => p.Name).ToListAsync(ct);
        return new GetProductsResult(list);
    }
}