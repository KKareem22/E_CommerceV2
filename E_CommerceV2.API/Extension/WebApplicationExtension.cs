using E_CommerceV2.Domain.Contracts;

namespace E_CommerceV2.API.Extension
{
    public static class WebApplicationExtension
    {
        public static async Task<WebApplication> SeedAndMigrateAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var seed = scope.ServiceProvider.GetKeyedService<IDataSeeder>("Catalog");
            var IdentitySeed = scope.ServiceProvider.GetKeyedService<IDataSeeder>("Identity");
            await seed.SeedDataAsync();
            await IdentitySeed.SeedDataAsync();
            return app;
        }


    }
}
