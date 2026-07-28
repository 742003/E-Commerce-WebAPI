using AutoMapper;
using EcommerceAPP.Application.DTO_s.Orders;
using EcommerceAPP.Application.Profiles;
using EcommerceAPP.Domain.Entities.Orders;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceG03.Application.Profiles
{
    public class OrderItemPictureUrlResolver(IOptions<UrlSettings> options) : IValueResolver<OrderItem, OrderItemDto, string>
    {
        private readonly UrlSettings settings = options.Value;

        public string Resolve(OrderItem source, OrderItemDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.Product.pictureUrl))
                return string.Empty;

            return $"{settings.BaseUrl}/Files/{source.Product.pictureUrl}";
        }
    }
}