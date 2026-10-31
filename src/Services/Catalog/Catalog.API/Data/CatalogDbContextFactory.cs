using Catalog.API.Data;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

// Used only by the dotnet ef tool at design time. Never used when the app runs.
public sealed class CatalogDbContextFactory : IDesignTimeDbContextFactory<CatalogDbContext>
{
    public CatalogDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<CatalogDbContext>()
        .UseSqlServer("Server=localhost;Database=catalogdb;Trusted_Connection=True")
        .Options;

        return new CatalogDbContext(options);
    }
}