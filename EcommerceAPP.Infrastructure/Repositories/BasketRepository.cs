using EcommerceAPP.Domain.Contracts;
using EcommerceAPP.Domain.Entities.Baskets;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace EcommerceAPP.Infrastructure.Repositories
{
    public class BasketRepository : IBasketRepository
    {
        private readonly IDatabase _database;

        public BasketRepository(IConnectionMultiplexer connection)
        {
            this._database = connection.GetDatabase();
        }
        public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? timeToLive=null, CancellationToken ct = default)
        {
            var Json = JsonSerializer.Serialize(basket);
            var success = await _database.StringSetAsync(basket.Id ,Json,timeToLive ?? TimeSpan.FromDays(30));   
            return success ? basket : null; 
        }

        public async Task<bool> DeleteBasketAsync(string Id, CancellationToken ct = default)
        {
           return await _database.KeyDeleteAsync(Id);
        }

        public async Task<CustomerBasket?> GetBasketAsync(string basketId, CancellationToken ct = default)
        {
            var basket = await _database.StringGetAsync(basketId);

            if (basket.IsNullOrEmpty) return null;  

            return JsonSerializer.Deserialize<CustomerBasket>(basket.ToString());

        }
    }
}
