namespace Catalog.API.Products.CreateProduct;

public sealed record CreateProductCommand(
    string Name,
    string Description,
    string Category,
    decimal Price,
    string? ImageUrl);

public sealed record CreateProductResult(Guid Id);


public static class CreateProductHandler
{
    public static CreateProductResult Handle(CreateProductCommand command, InMemoryProductStore store)
    {
        var product = new Product(
            Guid.NewGuid(),
            command.Name,
            command.Description,
            command.Category,
            command.Price,
            command.ImageUrl);

        store.Add(product);

        return new CreateProductResult(product.Id);
    }
}