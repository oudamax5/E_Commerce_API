
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.Coomon;
using E_Commerce.Domain.Entities.Orders;
using E_Commerce.Infrastructure.Data.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace E_Commerce.Infrastructure.DataSeeding;

public class CatalogDataSeeder(ECommerceDbContext _dbContext , ILogger<CatalogDataSeeder> logger) : IDataSeeder
{
    public async Task SeedDataAsync()
    {
        try
        {
            var PendingMigration = await _dbContext.Database.GetPendingMigrationsAsync();
            if (PendingMigration.Any())
                await _dbContext.Database.MigrateAsync();

            var seedRoot = Path.Combine(AppContext.BaseDirectory, "SeedData");
            await SeedIfEmptyAsync<ProductBrand, int>(seedRoot, "brands.json");
            await SeedIfEmptyAsync<ProductType, int>(seedRoot, "types.json");
            await SeedIfEmptyAsync<Product, int>(seedRoot, "products.json");
            await SeedIfEmptyAsync<DeliveryMethod, int>(seedRoot, "delivery.json");
           int res =  await _dbContext.SaveChangesAsync();
            if (res > 0)
                logger.LogInformation($"Data Seeding Completed Successfully . {res} Recoredes Added");
            else
                logger.LogInformation("No New Data Was Added During Sedding");


        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred during data seeding: {Message}", ex.Message);
            throw;
        }
    }
    private async Task SeedIfEmptyAsync<T,Tkey>(string SeedRoot,string FileName) where T : BaseEntity<Tkey>
    {
        if(await _dbContext.Set<T>().AnyAsync())
        {
            logger.LogInformation("Data Already Exists,Skipping Seeding");
            return;
        }
       var path = Path.Combine(SeedRoot, FileName);
        if (!File.Exists(path))
        {
            logger.LogInformation($"Seed File Not Found {path}");
            return;
        }
        var FileStream = File.OpenRead(path);
        var Option = new JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true
        };
        var Items = await JsonSerializer.DeserializeAsync<List<T>>(FileStream, Option);
        if(Items?.Any() ?? false)
            _dbContext.Set<T>().AddRange(Items);
        
    }
}
