using EcommerceApp.Api.Attributes;
using EcommerceAPP.Application.Common;
using EcommerceAPP.Application.Contracts;
using EcommerceAPP.Application.DTO_s;
using EcommerceAPP.Application.Params;
using EcommerceAPP.Domain.Common;
using EcommerceAPP.Domain.Entities.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApp.Api.Controllers
{
  
    public class ProductController(IproductServices productServices) : ApiBaseController
    {

        [HttpGet]
        [Authorize]
        [RedisCache(500000)]
        public async Task<ActionResult<PaginationResult<ProductDto>>> GetAllProduct([FromQuery]ProductQueryParams queryParams,CancellationToken ct)
        {
            var products = await productServices.GetAllProductsAsync(queryParams, ct);

            return ToActionResult<PaginationResult<ProductDto>>(products); 
          
        }

        [HttpGet("Brands")]
        public async Task<ActionResult<IReadOnlyList<BranDto>>> GetAllBrands(CancellationToken ct)
        {
            var brands = await productServices.GetAllProductBrandsAsync();

            var result = ToActionResult(brands);
            return result;
        }

        [HttpGet("Types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypes(CancellationToken ct)
        {
            var types = await productServices.GetAllProductTypesAsync();

            var result = ToActionResult(types);
            return result;
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProductById(int id ,CancellationToken ct)
        {
            var products = await productServices.GetByIdAsync(id);

            var result = ToActionResult(products);
            return result;
        }

    }
}
