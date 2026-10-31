using Carter;

using Catalog.API.Data;

using Microsoft.AspNetCore.Http.HttpResults;

namespace Catalog.API.Products.CreateProduct;

public sealed record CreateProductRequest(
    string Name,
    string Description,
    Guid CategoryId,
    decimal Price,
    string? ImageUrl) : IPricedRequest;

public sealed record CreateProductResponse(Guid Id); // 201

public sealed class CreateProductEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapProductsGroup()
            .MapPost("/", Handle)
            .WithName("CreateProduct")
            .WithSummary("Create a product")
            .WithPositivePrice();
    }

    private static async Task<Results<CreatedAtRoute<CreateProductResponse>, ValidationProblem>> Handle(
        CreateProductRequest request,
        CatalogDbContext db,
        CancellationToken ct)
    {
        var command = new CreateProductCommand(
            request.Name, request.Description, request.CategoryId, request.Price, request.ImageUrl);

        var result = await CreateProductHandler.Handle(command, db, ct);
        if (result is null)
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["categoryId"] = ["No category exists with this id."]
            });
        }

        return TypedResults.CreatedAtRoute(
            new CreateProductResponse(result.Id),
            ProductsApi.GetProductByIdRoute,
            new { id = result.Id });
    }
}
