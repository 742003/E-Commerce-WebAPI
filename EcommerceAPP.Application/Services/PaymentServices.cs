using AutoMapper;
using EcommerceAPP.Application.Common;
using EcommerceAPP.Application.Contracts;
using EcommerceAPP.Application.DTO_s.Baskets;
using EcommerceAPP.Application.Specifications;
using EcommerceAPP.Domain.Contracts;
using EcommerceAPP.Domain.Entities.Orders;
using EcommerceAPP.Domain.Entities.Products;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Application.Services
{
    public class PaymentServices : IPaymentServices
    {
        private readonly IBasketRepository basketRepository;
        private readonly IunitOfWork unitOfWork;
        private readonly IPaymentGateway paymentGateway;
        private readonly IMapper mapper;
        private readonly PaymentgateWaySettings _strip;

        public PaymentServices(IBasketRepository basketRepository,IunitOfWork unitOfWork
            ,IPaymentGateway paymentGateway,IOptions<PaymentgateWaySettings> stripSetting,IMapper mapper)
        {
            this.basketRepository = basketRepository;
            this.unitOfWork = unitOfWork;
            this.paymentGateway = paymentGateway;
            this.mapper = mapper;
            this._strip = stripSetting.Value;
        }


        public async Task<Result<BasketDto>> CreateOrUpdatePaymentIntentAsync(string basketId, CancellationToken ct=default)
        {
            //1.Check Basket and Items

            var basket = await basketRepository.GetBasketAsync(basketId, ct);

            if (basket is null) return Result<BasketDto>.Fail(Error.NotFound("Basket Not Found", $"Basket With Id {basketId} not Found"));

            if (basket.Items.Count == 0) return Result<BasketDto>.Fail(Error.Validation("Basket Is Empty", $"Basket With Id {basketId} Is Empty"));
            //----------------------------------------------------------------------------------------------------------------------------------
            //2.Check Product Is Exsist or not
            var productRepo = unitOfWork.GetReository<Product, int>();

            var ProductIds = basket.Items.Select(i => i.Id).ToHashSet();

            var products = await productRepo.GetAllWithSpecificationAsync(new ProductWithIdsSpecifications(ProductIds));

            foreach (var item in basket.Items)
            {
                var product = products.FirstOrDefault(P => P.Id == item.Id);

                if (product is null) return Result<BasketDto>.Fail(Error.NotFound("Product Not Found", $"Product With Id {item.Id} Is Empty"));

                item.Price = product.Price; 
            }
            var deliveryRepo=  unitOfWork.GetReository<DeliveryMethod,int>();   

            var DeliveryMethod = await deliveryRepo.GetByIdAsync(basket.DeliveryMethodId.Value, ct);

            if (DeliveryMethod is null) return Result<BasketDto>.Fail(Error.NotFound("Delivery Mehtod Not Found", $"Delivery Mehtod With Id {basket.DeliveryMethodId.Value} Is Empty"));

            basket.ShippingPrice = DeliveryMethod.Cost;

            var subTotal = basket.Items.Sum(i => i.Quantity * i.Price);

            var amount = (long)Math.Round(subTotal + DeliveryMethod.Cost * 100m);

            if (!string.IsNullOrEmpty(basket.PaymentIntentId))
            {
                var result = await paymentGateway.UpdatePaymentIntentAsync(basket.PaymentIntentId, amount, ct);
                basket.PaymentIntentId = result.PaymentIntentId;
                basket.ClientSecret = result.ClientSecret;
            }
            else
            {
                var result = await paymentGateway.CreatePaymentIntentAsync(amount, _strip.DefaultCurrency, ct);
                basket.PaymentIntentId = result.PaymentIntentId;
                basket.ClientSecret = result.ClientSecret;
            }

            await basketRepository.CreateOrUpdateBasketAsync(basket,ct:ct);

            return Result<BasketDto>.Ok(mapper.Map<BasketDto>(basket));
        }


    }




    public class PaymentgateWaySettings
    {
        public string SecretKey { get; set; } = default!;
        public string DefaultCurrency { get; set; } = "USD";
    }
}
