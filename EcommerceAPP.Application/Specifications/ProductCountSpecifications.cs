using EcommerceAPP.Application.Params;
using EcommerceAPP.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Application.Specifications
{
    public class ProductCountSpecifications:BaseSpecifications<Product, int>    
    {
 
        public ProductCountSpecifications(ProductQueryParams queryParams)

                : base(p => (!queryParams.brandId.HasValue || p.BrandId == queryParams.brandId)
                && (!queryParams.typeId.HasValue || p.TypeId == queryParams.typeId)
                 && (string.IsNullOrEmpty(queryParams.searchValue) || p.Name.ToLower().Contains(queryParams.searchValue.ToLower())))
        {



        }

    }
}
