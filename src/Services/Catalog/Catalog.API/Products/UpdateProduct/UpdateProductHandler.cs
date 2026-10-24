namespace Catalog.API.Products.UpdateProduct;

public sealed record UpdateProductCommand(
    Guid Id,
    string Name,
    string Description,
    string Category,
    decimal Price,
    string? ImageUrl);

public sealed record UpdateProductResult(bool Found);

public static class UpdateProductHandler
{

    public static UpdateProductResult Handle(UpdateProductCommand command, InMemoryProductStore store)
    {
        var product = new Product(
            command.Id,
            command.Name,
            command.Description,
            command.Category,
            command.Price,
            command.ImageUrl);

        return new UpdateProductResult(store.Update(product));
    }
}