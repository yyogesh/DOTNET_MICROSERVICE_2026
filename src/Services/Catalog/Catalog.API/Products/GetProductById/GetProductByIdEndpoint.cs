using Carter;

using Microsoft.AspNetCore.Http.HttpResults;

using Wolverine;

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

    private static async Task<Results<Ok<GetProductByIdResponse>, NotFound>> Handle(
        Guid id,
        IMessageBus bus,
        CancellationToken ct)
    {
        var result = await bus.InvokeAsync<GetProductByIdResult>(new GetProductByIdQuery(id), ct);

        if (result.Product is null)
        {
            return TypedResults.NotFound();
        }


        var p = result.Product;

        return TypedResults.Ok(new GetProductByIdResponse(p.Id, p.Name, p.Description, p.Category.Name, p.Price, p.ImageUrl));
    }
}