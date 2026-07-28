using EcommerceAPP.Domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Application.Specifications
{
    public class OrderSpecifications :BaseSpecifications<Order,Guid>
    {

        public OrderSpecifications(string email):
            base (o=>o.BuyerEmail == email)   
        {
            AddIncude(o => o.DeliveryMethod);
            AddIncude(o => o.Items);
            AddorderByDesc(o => o.OrderDate);  
                
        }


        public OrderSpecifications(Guid id , string email):
            base(o=>o.Id == id && o.BuyerEmail == email)
        {

        }

    }
}
