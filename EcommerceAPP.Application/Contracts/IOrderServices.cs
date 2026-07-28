using EcommerceAPP.Application.Common;
using EcommerceAPP.Application.DTO_s.Orders;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Application.Contracts
{
    public interface IOrderServices
    {
        Task<Result<OrderToReturnDto>> CreateOrderAsync (OrderDto orderDto,string email ,CancellationToken ct = default);  
        Task<Result<IReadOnlyList<OrderToReturnDto>>> GetAllOrderByEmailAsync (string email ,CancellationToken ct = default);
        Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetAllDeliveryMethodAsync (CancellationToken ct = default);

        Task<Result<OrderToReturnDto>> GetOrderByIdAndEmailAsync(Guid Id , string email, CancellationToken ct = default);

    }
}
