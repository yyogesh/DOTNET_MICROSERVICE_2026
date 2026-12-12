using Carter;

using Microsoft.AspNetCore.Http.HttpResults;

using Wolverine;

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
        IMessageBus bus, CancellationToken ct)
    {
        var result = await bus.InvokeAsync<DeleteProductResult>(new DeleteProductCommand(id), ct);

        return result.Found
            ? TypedResults.NoContent()
            : TypedResults.NotFound();
    }
}