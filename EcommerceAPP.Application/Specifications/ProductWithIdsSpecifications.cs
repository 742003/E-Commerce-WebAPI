using EcommerceAPP.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Application.Specifications
{
    public class ProductWithIdsSpecifications:BaseSpecifications<Product,int>
    {
        public ProductWithIdsSpecifications(IEnumerable<int> Ids) : base(p=> Ids.Contains(p.Id) )
        {
            
        }


    }
}
