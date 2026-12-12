namespace Catalog.API.Products.CreateProduct;

public sealed class ProductCreatedHandler(ILogger<ProductCreatedHandler> logger)
{
    public void Handle(ProductCreated message)
    {
        logger.LogInformation(
            "Product created: {ProductId} {ProductName} at {Price}",
            message.ProductId, message.Name, message.Price);
    }
}
