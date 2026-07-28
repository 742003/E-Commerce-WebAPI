using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Application.Contracts
{
    public interface ICacheServices
    {
        Task <string?> GetAsync (string cacheKey, CancellationToken ct = default); 
        Task  SetAsync (string cacheKey, object cashValue ,TimeSpan timeToLive,CancellationToken ct = default);

    }
}
