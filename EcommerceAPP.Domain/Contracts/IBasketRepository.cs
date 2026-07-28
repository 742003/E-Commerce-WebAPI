using EcommerceAPP.Domain.Entities.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Domain.Contracts
{
    public interface IBasketRepository
    {
       Task <CustomerBasket?> GetBasketAsync (string Id , CancellationToken ct  = default ); 
       Task <CustomerBasket?> CreateOrUpdateBasketAsync (CustomerBasket basket,TimeSpan? timeToLive = null,  CancellationToken ct  = default );

        Task <bool> DeleteBasketAsync(string basketId, CancellationToken ct = default );
    }
}
