using Carter;

using Microsoft.AspNetCore.Http.HttpResults;

using Wolverine;

namespace Catalog.API.Products.GetProducts;

// Query-string parameters, bound with [AsParameters]
public sealed record GetProductsRequest(string? Category, string? Search);

// A list row: everything a product list page shows. No description.
public sealed record GetProductsResponse(
    Guid Id,
    string Name,
    string Category,
    decimal Price,
    string? ImageUrl);


public sealed class GetProductsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapProductsGroup()
            .MapGet("/", Handle)
            .WithName("GetProducts")
            .WithSummary("List products")
            .WithDescription("Returns all products, optionally filtered by category and by a search term in the name.");
    }

    private static async Task<Ok<IReadOnlyList<GetProductsResponse>>> Handle(
        [AsParameters] GetProductsRequest request,
        IMessageBus bus, CancellationToken ct)
    {
        var result = await bus.InvokeAsync<GetProductsResult>(
            new GetProductsQuery(request.Category, request.Search), ct);

        IReadOnlyList<GetProductsResponse> response =
        [
            .. result.Products.Select(p =>
                new GetProductsResponse(p.Id, p.Name, p.Category.Name, p.Price, p.ImageUrl))
        ];

        return TypedResults.Ok(response);
    }
}