using AutoMapper;
using EcommerceAPP.Application.Common;
using EcommerceAPP.Application.Contracts;
using EcommerceAPP.Application.DTO_s.Orders;
using EcommerceAPP.Application.Specifications;
using EcommerceAPP.Domain.Contracts;
using EcommerceAPP.Domain.Entities.Orders;
using EcommerceAPP.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Application.Services
{
    public class OrderServices : IOrderServices
    {
        private readonly IMapper mapper;
        private readonly IunitOfWork unitOfWork;
        private readonly IBasketRepository basketRepository;

        public OrderServices(IMapper mapper ,IunitOfWork unitOfWork , IBasketRepository basketRepository)
        {
            this.mapper = mapper;
            this.unitOfWork = unitOfWork;
            this.basketRepository = basketRepository;
        }



        public async Task<Result<OrderToReturnDto>> CreateOrderAsync(OrderDto orderDto, string email, CancellationToken ct = default)
        {

            //**************     1     Validtion Bassskeeeeeet  Item   ******************

           var basket = await basketRepository.GetBasketAsync(orderDto.BasketId,ct);
            if (basket is null)
            {
                return Result<OrderToReturnDto>.Fail(Error.NotFound("Basket.NotFound", "Basket Is Not Found "));
            }

            if (basket.Items.Count==0)
            {
                return Result<OrderToReturnDto>.Fail(Error.Validation("Basket.Validation", "Basket Is Empty"));
            }

            //======================================================================================================
            //***********  2. get item From Basket Valdtion Products 
            //*********** Then get data from product >>>>> Makt it as Order 

            var ProductRepo = unitOfWork.GetReository<Product, int>();

            //Basket ...> Ids 

             var  productIds= basket.Items.Select(i => i.Id).ToHashSet();

            var products = await ProductRepo.GetAllWithSpecificationAsync( new ProductWithIdsSpecifications(productIds),ct);    

            var orederItems = new List<OrderItem>(basket.Items.Count);

            foreach (var item in basket.Items)
            {
                var product = products.FirstOrDefault(p => p.Id == item.Id);

                if (product is null)
                {
                    return Result<OrderToReturnDto>.Fail(Error.NotFound("Product.NotFound", "Product Is Not Found "));
                }

                orederItems.Add(new OrderItem()
                {
                    Price = product.Price,
                    Quantity = item.Quantity,   
                    Product= new ProductItemOrdered()
                    {
                        ProductId = product.Id,
                        pictureUrl = product.PictureUrl,
                        ProductName= product.Name,  
                    } 
                });

            }

            //======================================================================================================
            //3.Store order Address
            var orderAddress = mapper.Map<OrderAddress>(orderDto.ShippingAddress);

            //======================================================================================================
            //4.Store Delivery Method 

            var deliveryMethod = await unitOfWork.GetReository<DeliveryMethod,int>().GetByIdAsync(orderDto.DeliveryMethodId,ct);

            if (deliveryMethod is null)
            {
                return Result<OrderToReturnDto>.Fail(Error.NotFound("Delivery.NotFound", "Delivery Method Is Not Found  "));
            }


            //======================================================================================================
            //5 Calculations 

            var supTotal = orederItems.Sum(s=>s.Price * s.Quantity);

            //======================================================================================================
            //6 Generate Order 

            var order = new Order()
            {
                BuyerEmail = email,
                Items = orederItems,
                ShippingAddress = orderAddress,
                DeliveryMethod = deliveryMethod,
                SubTotal = supTotal,
                DeliveryMethodId = deliveryMethod.Id,
                PaymentIntentId=basket.PaymentIntentId
            };

            unitOfWork.GetReository<Order,Guid>().Add(order);
            var result= await unitOfWork.SaveChangesAsync();

            //======================================================================================================
            // 7 Return Ordeeeeeeeeeeeeeer 

            if (result <= 0)
            {
                return Result<OrderToReturnDto>.Fail(Error.Failer("Order.Failer", "Order Can  Not Created  "));
            }

            await basketRepository.DeleteBasketAsync(orderDto.BasketId,ct);

            return Result<OrderToReturnDto>.Ok(mapper.Map<OrderToReturnDto>(order));  


        }





        public async Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetAllDeliveryMethodAsync(CancellationToken ct = default)
        {
            var deliveryMethod = await unitOfWork.GetReository<DeliveryMethod, int>().GetAllAsync(ct);

            return Result<IReadOnlyList<DeliveryMethodDto>>.Ok(mapper.Map<IReadOnlyList<DeliveryMethodDto>>(deliveryMethod)); 
        }



        public async Task<Result<IReadOnlyList<OrderToReturnDto>>> GetAllOrderByEmailAsync(string email, CancellationToken ct = default)
        {
            var orders = await unitOfWork.GetReository<Order,Guid>().GetAllWithSpecificationAsync(new OrderSpecifications(email));

            return Result<IReadOnlyList<OrderToReturnDto>>.Ok(mapper.Map<IReadOnlyList<OrderToReturnDto>>(orders));

        }

        public async Task<Result<OrderToReturnDto>> GetOrderByIdAndEmailAsync(Guid Id, string email, CancellationToken ct = default)
        {
            var order = await unitOfWork.GetReository<Order, Guid>().GetByIdWithSpecificationsAsync(new OrderSpecifications(Id,email));

            if (order is null) 
            { 
                return Result<OrderToReturnDto>.Fail(Error.NotFound("Order.NotFound", "Order Is Not Found "));

            }

            return Result<OrderToReturnDto>.Ok(mapper.Map<OrderToReturnDto>(order));
        }
    }
    
}
