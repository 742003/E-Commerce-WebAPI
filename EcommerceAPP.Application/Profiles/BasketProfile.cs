using AutoMapper;
using EcommerceAPP.Application.DTO_s.Baskets;
using EcommerceAPP.Domain.Entities.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Application.Profiles
{
    public class BasketProfile:Profile
    {
        public BasketProfile()
        {
            CreateMap<CustomerBasket,BasketDto>().ReverseMap(); 
            CreateMap<BasketItem,BasketItemDto>().ReverseMap();

        }
    }
}
