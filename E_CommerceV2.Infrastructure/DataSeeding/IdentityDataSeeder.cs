using E_CommerceV2.Domain.Contracts;
using E_CommerceV2.Infrastructure.Identity.Data;
using E_CommerceV2.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace E_CommerceV2.Infrastructure.DataSeeding
{
    internal class IdentityDataSeeder : IDataSeeder
    {
        private readonly StoreIdentityDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<StoreIdentityDbContext> _logger;

        public IdentityDataSeeder(StoreIdentityDbContext dbContext, UserManager<ApplicationUser> userManager
            , RoleManager<IdentityRole> roleManager, ILogger<StoreIdentityDbContext> logger)
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync(ct);
                if (pendingMigrations.Any())
                    await _dbContext.Database.MigrateAsync(ct);
                if (!await _roleManager.Roles.AnyAsync(ct))
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }
                if (!await _userManager.Users.AnyAsync(ct))
                {
                    var superAdmin = new ApplicationUser()
                    {
                        DisplayName = "Kareem Mahdy",
                        Email = "Kareem22@gmail.com",
                        UserName = "KareemReda",
                        PhoneNumber = "01276983179"
                    };
                    var createResult = await _userManager.CreateAsync(superAdmin, "KareemReda22##");
                    if (createResult.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
                    }
                    else
                    {
                        var errors = string.Join("::", createResult.Errors.Select(e => e.Description));
                        _logger.LogWarning($"Can't Create a Default SuperAdmin ,Because  {errors}  .");
                    }
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Seed Identity Data Failed .");
                return;
            }




        }
    }
}
