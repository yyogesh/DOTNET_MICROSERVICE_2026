namespace Catalog.API.Products.GetProducts;

public sealed record GetProductsQuery(string? Category, string? Search);

public sealed record GetProductsResult(IReadOnlyList<Product> Products);

public static class GetProductsHandler
{
    public static GetProductsResult Handle(GetProductsQuery query, InMemoryProductStore store) =>
        new(store.Find(query.Category, query.Search));
}