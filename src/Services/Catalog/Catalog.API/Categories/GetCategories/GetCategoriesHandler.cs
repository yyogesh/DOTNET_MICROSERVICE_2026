using Catalog.API.Data;
using Catalog.API.Products;

using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Categories.GetCategories;

public sealed record GetCategoriesQuery;

public sealed record GetCategoriesResult(IReadOnlyList<Category> Categories);

public static class GetCategoriesHandler
{
    public static async Task<GetCategoriesResult> Handle(
        GetCategoriesQuery query, CatalogDbContext db, CancellationToken ct)
    {
        var list = await db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(ct);

        return new GetCategoriesResult(list);
    }
}
