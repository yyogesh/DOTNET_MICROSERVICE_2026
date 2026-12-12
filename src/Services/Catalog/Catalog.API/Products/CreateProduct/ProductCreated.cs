namespace Catalog.API.Products.CreateProduct;

// Event: a product was saved. Returned by CreateProductHandler as a cascading message.
public sealed record ProductCreated(Guid ProductId, string Name, decimal Price);
