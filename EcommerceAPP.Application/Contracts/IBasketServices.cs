using EcommerceAPP.Application.Common;
using EcommerceAPP.Application.DTO_s.Baskets;
using EcommerceAPP.Domain.Entities.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Application.Contracts
{
    public interface IBasketServices
    {

        Task<Result<BasketDto>> GetBasketAsync(string Id, CancellationToken ct = default);
        Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket,  CancellationToken ct = default);

        Task<Result<bool>> DeleteBasketAsync(string basketId, CancellationToken ct = default);


    }
}
