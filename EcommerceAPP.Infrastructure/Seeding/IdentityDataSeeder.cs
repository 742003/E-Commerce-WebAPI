using EcommerceAPP.Domain.Contracts;
using EcommerceAPP.Domain.Entities.Identity;
using EcommerceAPP.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Infrastructure.Seeding
{
    public class IdentityDataSeeder : IDataSeeder
    {
        private readonly StoreIdentityDbContext dbContext;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly ILogger<IdentityDataSeeder> logger;

        public IdentityDataSeeder(StoreIdentityDbContext dbContext,UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,ILogger<IdentityDataSeeder> logger)
        {
            this.dbContext = dbContext;
            this.userManager = userManager;
            this.roleManager = roleManager;
            this.logger = logger;
        }
        public async Task SeedAsync(CancellationToken ct = default)
        {

            try
            {

                var PendingMiration = await dbContext.Database.GetPendingMigrationsAsync(ct);

                if (PendingMiration.Any())
                    await dbContext.Database.MigrateAsync(ct);

                if (!await roleManager.Roles.AnyAsync(ct))
                {
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                    await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }

                if (!await userManager.Users.AnyAsync(ct))
                {
                    var admin = new ApplicationUser()
                    {
                        DisplayName = "Mohamed Alwakeel",
                        Email = "Mohamed@gmail.Com",
                        UserName = "Mohamed",
                        PhoneNumber = "01144829482"
                    };

                    var Result = await userManager.CreateAsync(admin, "Moh@med123");
                    if (Result.Succeeded)
                        await userManager.AddToRoleAsync(admin, "Admin");

                    else
                        logger.LogWarning("The user did Not Create");
                }
            }


            catch (Exception ex)
            {
                logger.LogError(ex, "Can Not Seed Data");
                throw;
            }
        }
             
        
    }
}
