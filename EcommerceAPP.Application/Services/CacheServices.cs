using EcommerceAPP.Application.Contracts;
using EcommerceAPP.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace EcommerceAPP.Application.Services
{
    public class CacheServices : ICacheServices
    {
        private readonly ICacheRepository cacheRepository;

        public CacheServices(ICacheRepository cacheRepository)
        {
            this.cacheRepository = cacheRepository;
        }

        public Task<string?> GetAsync(string cacheKey, CancellationToken ct = default)
        {
            return cacheRepository.GetAsync(cacheKey, ct);  
        }

        public Task SetAsync(string cacheKey, object cashValue, TimeSpan timeToLive, CancellationToken ct = default)
        {
            var Json = JsonSerializer.Serialize(cashValue, new JsonSerializerOptions

            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,  

            });

            return cacheRepository.SetAsync(cacheKey, Json, timeToLive, ct);
        }
    }
}
