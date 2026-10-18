using Catalog.API.Filters;

namespace Catalog.API.Products;

public static class ProductsApi
{
    public const string RoutePrefix = "/api/products";
    public const string Tag = "Products";
    public const string GetProductByIdRoute = "GetProductById";

    extension(IEndpointRouteBuilder app)
    {
        public RouteGroupBuilder MapProductsGroup() => app.MapGroup(RoutePrefix)
            .WithTags(Tag)
            .AddEndpointFilter<RequestTimingFilter>();
    }

    extension(RouteHandlerBuilder endpoint)
    {
        public RouteHandlerBuilder WithPrositivePrice() => 
        endpoint
        .AddEndpointFilter<PositivePriceFilter>()
        .ProducesValidationProblem();
    }

}