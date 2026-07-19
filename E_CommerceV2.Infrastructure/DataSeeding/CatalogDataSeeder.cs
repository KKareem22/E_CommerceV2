using E_CommerceV2.Domain.Common;
using E_CommerceV2.Domain.Contracts;
using E_CommerceV2.Domain.Entites.Products;
using E_CommerceV2.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace E_CommerceV2.Infrastructure.DataSeeding
{
    internal class CatalogDataSeeder(StoreDbContext dbContext, ILogger<CatalogDataSeeder> logger) : IDataSeeder
    {
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync(ct);
                if (pendingMigrations.Any())
                    await dbContext.Database.MigrateAsync(ct);
                //Seeding
                //C:\Users\Dell\source\repos\E_Commerce_V2\E_Commerce_V2.API\bin\Debug\net8.0\DataSeed
                var rootPath = Path.Combine(AppContext.BaseDirectory, "DataSeed");
                await SeedIfEmpty<ProductBrand, int>(rootPath, "brands.json", ct);
                await SeedIfEmpty<ProductType, int>(rootPath, "types.json", ct);
                await SeedIfEmpty<Product, int>(rootPath, "products.json", ct);
                int result = await dbContext.SaveChangesAsync(ct);
                if (result > 0)
                    logger.LogInformation($"{result} added .");
                else
                    logger.LogInformation("DataBase Already Seeded .");
            }
            catch
            {

            }
        }

        private async Task SeedIfEmpty<T, TKey>(string rootPath, string fileName, CancellationToken ct) where T : BaseEntity<TKey>
        {
            if (await dbContext.Set<T>().AnyAsync())
            {
                logger.LogInformation("Table Already Has Data .");
                return;
            }
            var FilePath = Path.Combine(rootPath, fileName);
            if (!File.Exists(FilePath))
            {
                logger.LogWarning($"File {fileName} is not Found .");
                return;
            }
            using var fileStream = File.OpenRead(FilePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            var items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream, options, ct);
            if (items?.Any() ?? false)
                dbContext.Set<T>().AddRange(items);
        }



    }
}
