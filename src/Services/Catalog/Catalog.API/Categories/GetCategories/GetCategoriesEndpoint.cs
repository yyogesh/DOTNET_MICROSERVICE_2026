using Carter;

using Catalog.API.Data;

using Microsoft.AspNetCore.Http.HttpResults;

namespace Catalog.API.Categories.GetCategories;

// A list row: what a client needs to pick a category for a product.
public sealed record GetCategoriesResponse(Guid Id, string Name);

public sealed class GetCategoriesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapCategoriesGroup()
            .MapGet("/", Handle)
            .WithName("GetCategories")
            .WithSummary("List categories")
            .WithDescription("Returns every category's id and name, so clients can pick a categoryId without knowing the seed ids.");
    }

    private static async Task<Ok<IReadOnlyList<GetCategoriesResponse>>> Handle(
        CatalogDbContext db, CancellationToken ct)
    {
        var result = await GetCategoriesHandler.Handle(new GetCategoriesQuery(), db, ct);

        IReadOnlyList<GetCategoriesResponse> response =
        [
            .. result.Categories.Select(c => new GetCategoriesResponse(c.Id, c.Name))
        ];

        return TypedResults.Ok(response);
    }
}
