using E_Commerce.Domain.Contracts;

namespace E_Commerce.API.Extension;

public static class WebApplicationExtension
{
    public static async Task<WebApplication> SeedAndMigrate(this WebApplication app)
    {
        var Scope = app.Services.CreateScope();
        var DataSeeder = Scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Catalog");
        var IdentitySeeder = Scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Identity");
        await DataSeeder.SeedDataAsync();
        await IdentitySeeder.SeedDataAsync();
        return app;
    }
}
