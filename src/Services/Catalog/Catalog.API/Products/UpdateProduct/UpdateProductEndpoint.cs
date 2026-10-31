using Carter;

using Catalog.API.Data;

using Microsoft.AspNetCore.Http.HttpResults;

namespace Catalog.API.Products.UpdateProduct;

public sealed record UpdateProductRequest(
    string Name,
    string Description,
    Guid CategoryId,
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

    private static async Task<Results<NoContent, NotFound, ValidationProblem>> Handle(
        Guid id,
        UpdateProductRequest request,
        CatalogDbContext db,
        CancellationToken ct)
    {
        var command = new UpdateProductCommand(
            id, request.Name, request.Description, request.CategoryId, request.Price, request.ImageUrl);

        var result = await UpdateProductHandler.Handle(command, db, ct);

        return result.Outcome switch
        {
            UpdateProductOutcome.Updated => TypedResults.NoContent(),
            UpdateProductOutcome.ProductNotFound => TypedResults.NotFound(),
            _ => TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["categoryId"] = ["No category exists with this id."]
            })
        };
    }
}