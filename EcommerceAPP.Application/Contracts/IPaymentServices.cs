using EcommerceAPP.Application.Common;
using EcommerceAPP.Application.DTO_s.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Application.Contracts
{
    public interface IPaymentServices
    {

        Task<Result<BasketDto>> CreateOrUpdatePaymentIntentAsync(string basketId, CancellationToken ct = default);

    }
}
