using Carter;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Catalog.API.Products.UpdateProduct;

public sealed record UpdateProductRequest(
    string Name,
    string Description,
    string Category,
    decimal Price,
    string? ImageUrl) : IPricedRequest;

public sealed class UpdateProductEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapProductsGroup()
            .MapPut("/{id:guid}", Handle)
            .WithName("UpdateProduct")
            .WithSummary("Replace a product")
            .WithPositivePrice();
    }

    private static Results<NoContent, NotFound> Handle(
        Guid id,
        UpdateProductRequest request,
        InMemoryProductStore store)
    {
        var command = new UpdateProductCommand(
            id, request.Name, request.Description, request.Category, request.Price, request.ImageUrl);

        var result = UpdateProductHandler.Handle(command, store);

        return result.Found
            ? TypedResults.NoContent()
            : TypedResults.NotFound();
    }
}