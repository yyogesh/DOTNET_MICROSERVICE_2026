using Carter;

using Catalog.API.Data;

using Microsoft.AspNetCore.Http.HttpResults;

namespace Catalog.API.Products.DeleteProduct;

public sealed class DeleteProductEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapProductsGroup()
            .MapDelete("/{id:guid}", Handle)
            .WithName("DeleteProduct")
            .WithSummary("Delete a product");
    }

    private static async Task<Results<NoContent, NotFound>> Handle(
        Guid id,
        CatalogDbContext db, CancellationToken ct)
    {
        var result = await DeleteProductHandler.Handle(new DeleteProductCommand(id), db, ct);

        return result.Found
            ? TypedResults.NoContent()
            : TypedResults.NotFound();
    }
}