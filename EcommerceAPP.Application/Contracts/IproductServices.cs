using EcommerceAPP.Application.Common;
using EcommerceAPP.Application.DTO_s;
using EcommerceAPP.Application.Params;
using EcommerceAPP.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Application.Contracts
{
    public interface IproductServices
    {
        Task <Result<PaginationResult<ProductDto>>> GetAllProductsAsync (ProductQueryParams queryParams, CancellationToken ct = default);
        Task <Result<IReadOnlyList<BranDto>>> GetAllProductBrandsAsync (CancellationToken ct = default);
        Task <Result<IReadOnlyList<TypeDto>>> GetAllProductTypesAsync (CancellationToken ct = default);

        Task <Result<ProductDto>> GetByIdAsync(int  id, CancellationToken ct = default);

    }
}
