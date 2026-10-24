namespace Catalog.API.Products.DeleteProduct;

public sealed record DeleteProductCommand(Guid Id);

public sealed record DeleteProductResult(bool Found);

public static class DeleteProductHandler
{
    public static DeleteProductResult Handle(DeleteProductCommand command, InMemoryProductStore store) =>
        new(store.Remove(command.Id));
}