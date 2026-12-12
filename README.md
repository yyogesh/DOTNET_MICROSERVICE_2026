EShop/
├─ .editorconfig
├─ Directory.Build.props
├─ Directory.Packages.props      ← added today (Step 5)
├─ global.json
├─ EShop.slnx
└─ src/
   ├─ Aspire/
   │  ├─ EShop.AppHost/
   │  └─ EShop.ServiceDefaults/
   └─ Services/
      └─ Catalog/
         └─ Catalog.API/



mkdir EShop && cd EShop
git init
dotnet new gitignore
dotnet new editorconfig
dotnet new globaljson --sdk-version 10.0.100 --roll-forward latestFeature
dotnet new sln -n EShop



[*.cs]
# Namespaces: one line, no extra indentation
csharp_style_namespace_declarations = file_scoped:warning

# Prefer var when the type is obvious
csharp_style_var_when_type_is_apparent = true:suggestion

# Private fields are _camelCase
dotnet_naming_rule.private_fields_underscore.severity = warning
dotnet_naming_rule.private_fields_underscore.symbols = private_fields
dotnet_naming_rule.private_fields_underscore.style = underscore_camel
dotnet_naming_symbols.private_fields.applicable_kinds = field
dotnet_naming_symbols.private_fields.applicable_accessibilities = private
dotnet_naming_style.underscore_camel.capitalization = camel_case
dotnet_naming_style.underscore_camel.required_prefix = _



dotnet new aspire-apphost         -n EShop.AppHost         -o src/Aspire/EShop.AppHost
dotnet new aspire-servicedefaults -n EShop.ServiceDefaults -o src/Aspire/EShop.ServiceDefaults
dotnet new web                    -n Catalog.API           -o src/Services/Catalog/Catalog.API


dotnet sln add src/Aspire/EShop.AppHost --solution-folder Aspire
dotnet sln add src/Aspire/EShop.ServiceDefaults --solution-folder Aspire
dotnet sln add src/Services/Catalog/Catalog.API --solution-folder Services/Catalog



dotnet add src/Services/Catalog/Catalog.API reference src/Aspire/EShop.ServiceDefaults
dotnet add src/Aspire/EShop.AppHost reference src/Services/Catalog/Catalog.API


dotnet add src/Aspire/EShop.AppHost package Aspire.Hosting.SqlServer





app.MapGet("/onion", () =>
    {
        Console.WriteLine("    handler");
        return TypedResults.Ok("done");
    })
    .AddEndpointFilter(async (context, next) =>
    {
        Console.WriteLine("A: before");          // on the way in
        var result = await next(context);        // go one layer deeper
        Console.WriteLine("A: after");           // on the way out
        return result;
    })
    .AddEndpointFilter(async (context, next) =>
    {
        Console.WriteLine("  B: before");
        var result = await next(context); // function exe
        Console.WriteLine("  B: after");
        return result;
    });


<!-- A: before
  B: before
    handler
  B: after
A: after -->


double a = 0.1 + 0.2;
Console.WriteLine(a == 0.3); 

# 0.30000000000000004



dotnet add src/Services/Catalog/Catalog.API package Microsoft.AspNetCore.OpenApi
dotnet add src/Services/Catalog/Catalog.API package Scalar.AspNetCore



[FromRoute], [FromQuery], [FromHeader], [FromBody], [FromServices]


dotnet dev-certs https --trust


415


dotnet add src/Services/Catalog/Catalog.API package Carter


public static class StringExtensions
{
    public static bool IsValidEmail(this string email)
    {
        return email.Contains("@");
    }
}

string email = "test@gmail.com";

bool result = email.IsValidEmail();


public static class StringExtensions
{
    extension(string email)
    {
        public bool IsValidEmail()
        {
            return email.Contains("@");
        }

        public bool IsValidEmail()
        {
            return email.Contains("@");
        }
    }
}


src/Services/Catalog/Catalog.API/
├── Filters/
│   └── RequestTimingFilter.cs          ← unchanged
├── Products/
│   ├── Product.cs                      ← unchanged
│   ├── InMemoryProductStore.cs         ← now stores Products, makes no decisions
│   ├── IPricedRequest.cs               ← moved out of ProductRequests.cs
│   ├── PositivePriceFilter.cs          ← unchanged
│   ├── ProductsApi.cs                  ← NEW: shared constants + C# 14 extension members
│   ├── GetProducts/
│   │   ├── GetProductsEndpoint.cs      ← Request, Response, Carter module
│   │   └── GetProductsHandler.cs       ← Query, Result, Handler
│   ├── GetProductById/
│   │   ├── GetProductByIdEndpoint.cs
│   │   └── GetProductByIdHandler.cs
│   ├── CreateProduct/
│   │   ├── CreateProductEndpoint.cs
│   │   └── CreateProductHandler.cs
│   ├── UpdateProduct/
│   │   ├── UpdateProductEndpoint.cs
│   │   └── UpdateProductHandler.cs
│   └── DeleteProduct/
│       ├── DeleteProductEndpoint.cs
│       └── DeleteProductHandler.cs
├── Catalog.API.http                    ← two expectations updated
└── Program.cs                          ← AddCarter + MapCarter




db.Products.add(product)

SaveChangesAsync()


dotnet add package Aspire.Microsoft.EntityFrameworkCore.SqlServer


dotnet add package Microsoft.EntityFrameworkCore.Design

productName
string  ==> nvarchar(max) 2GB


dotnet ef migrations add InitialCreate --output-dir Data/Migrations


dotnet ef migrations script


Command Query Responsibility Segregation



1.  Wolverine is a free .NET library that delivers messages to handlers, inside one service today and between services through RabbitMQ in Phase 4.
2.  A handler is a plain class with a Handle method; Wolverine finds it by its name, with no registration code and no interfaces to implement.
3.  When the app starts, Wolverine writes a small piece of C# code for each handler that creates the services and calls our method. Since Wolverine 6, the compiler for that code is in a separate package, WolverineFx.RuntimeCompilation.




• IMessageBus bus replaces CatalogDbContext db. The endpoint no longer knows a database exists.
• bus.InvokeAsync<GetProductByIdResult>(...) in plain words: "Find whoever handles this message, run it now, wait, and give me back the answer of this type."
• new GetProductByIdQuery(id) is the message. Wolverine looks at its type to find the handler.
• ct is passed on, and Wolverine gives it to the handler's CancellationToken parameter.
• result.Product is null replaces result is null. The rest is the same as Day 4.



Our handlers are static and get services as method parameters. A handler can also be a normal class that gets services in its constructor, like a controller. We need the second style in Prompt 6, for one simple reason: C# does not allow a static class inside <...>, so a static handler cannot ask for ILogger<ItsOwnName>.