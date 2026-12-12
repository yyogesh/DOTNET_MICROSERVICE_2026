using Catalog.API.Filters;

namespace Catalog.API.Categories;

public static class CategoriesApi
{
    public const string RoutePrefix = "/api/categories";
    public const string Tag = "Categories";

    extension(IEndpointRouteBuilder app)
    {
        public RouteGroupBuilder MapCategoriesGroup() => app.MapGroup(RoutePrefix)
            .WithTags(Tag)
            .AddEndpointFilter<RequestTimingFilter>();
    }
}
