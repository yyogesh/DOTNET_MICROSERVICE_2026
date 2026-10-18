namespace Catalog.API.Products.GetProductById;

public sealed record GetProductByIdQuery(Guid Id);

public sealed record GetProductByIdResult(Product Product);

public static class GetProductByIdHandler
{
    public static GetProductByIdResult? Handle(GetProductByIdQuery query, InMemoryProductStore store) => 
        store.GetById(query.Id) is { } product ? new GetProductByIdResult(product) : null;
    
}