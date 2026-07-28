using EcommerceAPP.Application.Params;
using EcommerceAPP.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EcommerceAPP.Application.Specifications
{
    public class ProductSpecifications:BaseSpecifications<Product,int>
    {
        public ProductSpecifications( ProductQueryParams queryParams)

           : base(p=>(!queryParams.brandId.HasValue ||  p.BrandId== queryParams.brandId)
           && (!queryParams.typeId.HasValue || p.TypeId == queryParams.typeId) 
            && (string.IsNullOrEmpty(queryParams.searchValue) || p.Name.ToLower().Contains(queryParams.searchValue.ToLower())) )
        {
            AddIncude(p => p.Brand);
            AddIncude(p => p.Type);

            switch (queryParams.sort)
            {
                case ProductSortingOptions.NameAsc: AddorderBy(p => p.Name); break; 
                case ProductSortingOptions.NameDesc: AddorderByDesc(p => p.Name); break; 
                case ProductSortingOptions.PriceAsc: AddorderBy(p => p.Price); break; 
                case ProductSortingOptions.PriceDesc: AddorderByDesc(p => p.Price); break;

                _: break;
            }

            ApplyPagination(queryParams.PageSize, queryParams.pageIndex);
         
        }

        public ProductSpecifications(int id ) : base(p=>p.Id == id )
        {
            AddIncude(p => p.Brand);
            AddIncude(p => p.Type);
        }



    }
}
