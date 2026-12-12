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