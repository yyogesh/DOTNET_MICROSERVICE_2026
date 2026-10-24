using Carter;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Catalog.API.Products.CreateProduct;

public sealed record CreateProductRequest(
    string Name,
    string Description,
    string Category,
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

    private static CreatedAtRoute<CreateProductResponse> Handle(
        CreateProductRequest request,
        InMemoryProductStore store)
    {
        var command = new CreateProductCommand(
            request.Name, request.Description, request.Category, request.Price, request.ImageUrl);

        var result = CreateProductHandler.Handle(command, store);

        return TypedResults.CreatedAtRoute(
            new CreateProductResponse(result.Id),
            ProductsApi.GetProductByIdRoute,
            new { id = result.Id });
    }
}
