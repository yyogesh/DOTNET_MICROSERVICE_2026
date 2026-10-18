using Carter;

using Microsoft.AspNetCore.Http.HttpResults;

namespace Catalog.API.Products.GetProductById;


public sealed record GetProductByIdResponse(
    Guid Id,
    string Name,
    string Description,
    string Category,
    decimal Price,
    string? ImageUrl);


public sealed class GetProductByIdEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapProductsGroup()
            .MapGet("/{id:guid}", Handle)
            .WithName(ProductsApi.GetProductByIdRoute)
            .WithSummary("Get a product by id");
    }

    private static Results<Ok<GetProductByIdResponse>, NotFound> Handle(
        Guid id,
        InMemoryProductStore store)
    {
        var result = GetProductByIdHandler.Handle(new GetProductByIdQuery(id), store);
        if (result is null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(new GetProductByIdResponse(
            result.Product.Id,
            result.Product.Name,
            result.Product.Description,
            result.Product.Category,
            result.Product.Price,
            result.Product.ImageUrl
        ));
    }
}