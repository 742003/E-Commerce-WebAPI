using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Domain.Contracts
{
    public interface ICacheRepository
    {

        Task<string?> GetAsync(string cacheKey,CancellationToken ct = default);
        Task SetAsync(string cacheKey,string cachValue,TimeSpan timeToLive,CancellationToken ct = default);



    }
}
