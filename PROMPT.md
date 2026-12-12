I am starting Day 5 of my course. Do not change any files.

Read the Catalog service in src/Services/Catalog/Catalog.API,
especially the Products folder and my GetCategories slice.

For each slice, tell me:
1. Is it a command (changes data) or a query (only reads)?
2. Which handler class and method does the endpoint call,
   and which parameters does the endpoint pass by hand?
3. Can the handler return null? If yes, when?

Answer in one short table, in simple English.


Add Wolverine 6 to Catalog.API as an in-process mediator.

1. Add the NuGet packages WolverineFx and WolverineFx.RuntimeCompilation.
   We use Central Package Management, so the versions go in
   Directory.Packages.props. Both packages must have the same version.
2. In Catalog.API/Program.cs, call builder.Host.UseWolverine right after
   the AddSqlServerDbContext line. Inside it, call opts.UseRuntimeCompilation()
   and nothing else.
3. In the ServiceDefaults project, add the "Wolverine" activity source
   to the OpenTelemetry tracing setup.

Do not change any endpoint or handler yet.
Do not add RabbitMQ, an outbox, persistence or any other Wolverine feature.

When done, build the solution



Move only the GetProductById slice to Wolverine.

Rules:
- The endpoint takes IMessageBus instead of CatalogDbContext and calls
  bus.InvokeAsync<GetProductByIdResult>(new GetProductByIdQuery(id), ct).
- Wolverine ignores a null return value, so the handler must never return null.
  Change GetProductByIdResult to hold a nullable Product, and always
  return a result object. The endpoint checks result.Product for null.
- Keep the handler a public static class with a static Handle method.
  Do not add interfaces like IRequest or IRequestHandler.
  Do not register the handler in Program.cs; Wolverine finds it by name.
- Keep the HTTP behaviour exactly the same: 200 with the product, 404 when not found.

Show the diff for both files and explain each change in two or three lines.




Now move GetProducts, CreateProduct, UpdateProduct, DeleteProduct and
GetCategories to Wolverine, the same way as @GetProductByIdEndpoint.cs.

- Every endpoint uses IMessageBus and InvokeAsync<TResult>, with the exact
  result type its handler returns.
- If a handler can return null, change its result so it always returns an
  object. For CreateProduct: CreateProductResult holds a nullable Guid Id,
  and null means the category does not exist.
- Do not change a handler that already never returns null.
- After the change, no endpoint file may mention CatalogDbContext.
- Keep all routes, status codes and response JSON exactly the same.

Build, then give me a table: slice, files changed, and why.


Do not change any files.

We never registered our handlers in Program.cs, but Wolverine finds them.
Explain how, using @GetProductByIdHandler.cs as the example.

1. Which rules must the class and the method follow?
2. How does Wolverine know which handler belongs to which message?
3. Where do the db and ct parameters come from?
4. Which projects does Wolverine search for handlers?
5. Give me two small changes that would make Wolverine NOT find this handler.

Use simple English and short answers.




Add a ProductCreated event to the CreateProduct slice, as a Wolverine
cascading message.

1. In Products/CreateProduct, create a record
   ProductCreated(Guid ProductId, string Name, decimal Price).
2. In the same folder, create ProductCreatedHandler: a normal (non-static)
   class that gets ILogger<ProductCreatedHandler> in its constructor and
   logs one structured line with the id, name and price.
3. Change CreateProductHandler to return a tuple
   (CreateProductResult, ProductCreated?). Return the event only when a
   product was saved; return null for the event when the category
   does not exist.

Do not change CreateProductEndpoint. It must keep calling
InvokeAsync<CreateProductResult>.
Do not inject IMessageBus or call PublishAsync inside the handler;
use the return value.

After the code, explain in simple words how Wolverine decides which tuple
item goes back to the endpoint and what happens to the other one.



Add a short section "Wolverine conventions" to CLAUDE.md in the repo root.
Keep it under 12 lines. Include these rules:

- Wolverine 6 (WolverineFx + WolverineFx.RuntimeCompilation) is our mediator.
  Never use MediatR, IRequest or IRequestHandler.
- Handlers: public class ending in Handler, method named Handle, message as
  the first parameter. Static class with method injection by default;
  instance class only when constructor injection is needed (e.g. ILogger<T>).
- Never register handlers by hand; Wolverine discovers them.
- Endpoints use IMessageBus.InvokeAsync<TResult>, never a DbContext.
- Handlers called with InvokeAsync<T> never return null; put the null inside
  the result record.
- Publish events by returning them (cascading messages), not with PublishAsync.

Show me the new section.