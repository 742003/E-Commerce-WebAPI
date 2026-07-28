using AutoMapper;
using EcommerceAPP.Application.Common;
using EcommerceAPP.Application.Contracts;
using EcommerceAPP.Application.DTO_s;
using EcommerceAPP.Application.Params;
using EcommerceAPP.Application.Specifications;
using EcommerceAPP.Domain.Common;
using EcommerceAPP.Domain.Contracts;
using EcommerceAPP.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Application.Services
{
    public class ProductServices : IproductServices
    {
        private readonly IunitOfWork unitOfWork;
        private readonly IMapper mapper;

        public ProductServices(IunitOfWork unitOfWork , IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }


        public async Task<Result<IReadOnlyList<BranDto>>> GetAllProductBrandsAsync(CancellationToken ct = default)
        {
           var Brands = await unitOfWork.GetReository<ProductsBrand,int>().GetAllAsync(ct);  

            var MappedBrand = mapper.Map<IReadOnlyList<ProductsBrand>,IReadOnlyList<BranDto>>(Brands);

            return Result<IReadOnlyList <BranDto>>.Ok(MappedBrand);        
        }

        public async Task<Result<PaginationResult<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams,  CancellationToken ct = default)
        {
            var spec = new ProductSpecifications(queryParams);  
            var product = await unitOfWork.GetReository<Product, int>().GetAllWithSpecificationAsync(spec, ct);

            var CountSpec = new ProductCountSpecifications(queryParams);
            var totalCount = await unitOfWork.GetReository<Product, int>().GetProductCountWithSpecifitationAsync(CountSpec, ct);

            var Mappedproduct = mapper.Map<IReadOnlyList<Product>, IReadOnlyList<ProductDto>>(product);

            return Result< PaginationResult<ProductDto>>.Ok(new PaginationResult<ProductDto>(Mappedproduct,queryParams.pageIndex
                ,product.Count, totalCount));
        }
        

        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllProductTypesAsync(CancellationToken ct = default)
        {
            var Type = await unitOfWork.GetReository<ProductsType,int>().GetAllAsync(ct);

            var MappedType = mapper.Map<IReadOnlyList<ProductsType>, IReadOnlyList<TypeDto>>(Type);

            return Result<IReadOnlyList<TypeDto>>.Ok(MappedType);
        }

        public async Task<Result<ProductDto>> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var spec = new ProductSpecifications(id);
            var products=  await unitOfWork.GetReository<Product,int>().GetByIdWithSpecificationsAsync(spec, ct);

            if (products is null)
            {
                return Result<ProductDto>.Fail(Error.NotFound("Product.NotFound ",$"Product With ID {id} Is Not Found"));   
            } 

          var mappedProducts = mapper.Map<Product,ProductDto>(products); 
            
            return mappedProducts;    
        }
    }
}
