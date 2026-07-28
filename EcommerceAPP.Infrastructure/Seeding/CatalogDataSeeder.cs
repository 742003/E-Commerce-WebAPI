using EcommerceAPP.Domain.Contracts;
using EcommerceAPP.Domain.Entities.Orders;
using EcommerceAPP.Domain.Entities.Products;
using EcommerceAPP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace EcommerceAPP.Infrastructure.Seeding
{
    public class CatalogDataSeeder(StoreDbContext dbContext, ILogger<CatalogDataSeeder> logger) : IDataSeeder
    {
        public async Task SeedAsync(CancellationToken ct = default)
        {
            try
            {

                var pending = await dbContext.Database.GetPendingMigrationsAsync();

                if (pending.Count() > 0)
                  await dbContext.Database.MigrateAsync();


                var SeedPath = Path.Combine(AppContext.BaseDirectory, "DataSeed");

                await SeedIfEmptyAsync<ProductsBrand>(SeedPath, "brands.Json", ct);
                await SeedIfEmptyAsync<ProductsType>(SeedPath, "types.Json", ct);
                await SeedIfEmptyAsync<Product>(SeedPath, "products.Json", ct);
                await SeedIfEmptyAsync<DeliveryMethod>(SeedPath, "delivery.Json", ct);


            }

            catch (Exception ex)   
            {
                logger.LogError(ex, "Faild To Seed Data");
                throw;
            
            }   
           
        }

        private async Task SeedIfEmptyAsync<T>(string root, string fileName, CancellationToken ct) where T : class
        {
            if (await dbContext.Set<T>().AnyAsync(ct)) return;

            var filepath = Path.Combine(root, fileName);

            if (!File.Exists(filepath))
            {
                logger.LogWarning($"Seed File Not Found  {filepath}");
                return;
            }
            ;

            await using var stream = File.OpenRead(filepath);

            var items = await JsonSerializer.DeserializeAsync<List<T>>(stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }, ct);

            if (items?.Count > 0)
            {
                await dbContext.Set<T>().AddRangeAsync(items, ct);
            }

            await dbContext.SaveChangesAsync(ct);

        }

    }
}
