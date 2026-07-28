using EcommerceAPP.Domain.Contracts;
using EcommerceAPP.Infrastructure.Data;
using EcommerceAPP.Infrastructure.Seeding;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApp.Api.Extentions
{
    public static class ProgramExtentions
    {
        public static async Task MigrationAndSeedAsync(this WebApplication app)
        {
            var scope = app.Services.CreateScope();
            var seeder = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Catalog");
            await seeder.SeedAsync();


            var IdentitySeeder = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Identity");
            await IdentitySeeder.SeedAsync();



        }

    }
}
