using AutoMapper;
using EcommerceAPP.Application.Common;
using EcommerceAPP.Application.Contracts;
using EcommerceAPP.Application.DTO_s.Baskets;
using EcommerceAPP.Domain.Contracts;
using EcommerceAPP.Domain.Entities.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Application.Services
{
    public class BasketServices : IBasketServices
    {
        private readonly IBasketRepository basketRepository;
        private readonly IMapper mapper;

        public BasketServices(IBasketRepository basketRepository,IMapper mapper)
        {
            this.basketRepository = basketRepository;
            this.mapper = mapper;
        }
        public async Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket, CancellationToken ct = default)
        {
            var customerbasket = mapper.Map<CustomerBasket>(basket);
            var result = await basketRepository.CreateOrUpdateBasketAsync(customerbasket,TimeSpan.FromDays(5),ct);

            return result is not null ? Result<BasketDto>.Ok(mapper.Map<BasketDto>(result)) : Result<BasketDto>.Fail
                (Error.Failer("CreateOrUpdateBAsket.Failure" , "Can Not Set This Basket"));
        }

        public async Task<Result<bool>> DeleteBasketAsync(string basketId, CancellationToken ct = default)
        {
           var result = await basketRepository.DeleteBasketAsync(basketId, ct);

            return result ? Result<bool>.Ok(true) : Result<bool>.Fail(Error.Failer("DeleteBasket.Failure", "Can Not Delete This BAsket"));
        }

        public async Task<Result<BasketDto>> GetBasketAsync(string Id, CancellationToken ct = default)
        {
            var basket = await basketRepository.GetBasketAsync(Id, ct);

            if (basket == null)
                return Result<BasketDto>.Fail(Error.NotFound("GetBasket.NotFound", "Can Not Find This BAsket"));
            return Result<BasketDto>.Ok(mapper.Map<BasketDto> (basket));   
        }
    }
}
