using Carter;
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

    private static Results<NoContent, NotFound> Handle(
        Guid id,
        InMemoryProductStore store)
    {
        var result = DeleteProductHandler.Handle(new DeleteProductCommand(id), store);

        return result.Found
            ? TypedResults.NoContent()
            : TypedResults.NotFound();
    }
}