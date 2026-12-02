

using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Identity.Data;
using E_Commerce.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.DataSeeding
{
    public class IdentityDataSeeder : IDataSeeder
    {
        private readonly StoreIdentityDbContext dbContext;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;

        public IdentityDataSeeder(StoreIdentityDbContext dbContext,UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager )
        {
            this.dbContext = dbContext;
            this.userManager = userManager;
            this.roleManager = roleManager;
        }

        
        public async Task SeedDataAsync()
        {
            var PendingMigration = await dbContext.Database.GetAppliedMigrationsAsync();
            if (PendingMigration.Any())
            {
                await dbContext.Database.MigrateAsync();
            }
            if(!await roleManager.Roles.AnyAsync())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }
            if(!await userManager.Users.AnyAsync())
            {
                var SuperAdmin = new ApplicationUser()
                {
                    DisplayName = "Mahmoud Mohamed",
                    Email = "Mahmoud55@gmail.com",
                    UserName = "MahmoudMohamed",
                    PhoneNumber = "01068085705",
                };
                var CreationResult = await userManager.CreateAsync(SuperAdmin, "P@ssw0rd");
                if (CreationResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(SuperAdmin, "SuperAdmin");
                }
            }
        }
    }
}
