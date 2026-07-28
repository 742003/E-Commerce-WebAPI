using EcommerceAPP.Application.Common;
using EcommerceAPP.Application.DTO_s.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Application.Contracts
{
    public interface IIdentityServices
    {
        // Looooooogin &&&&&&&&&&&&& Register
        Task <Result<IdentityuserResult>>  FindByEmailAsync (string email,CancellationToken ct = default);   
        Task <Result<bool>>  CheckPasswordAsync  (string email,string password ,CancellationToken ct = default);   
        Task <Result<IdentityuserResult>> CreateUser (RegisterDto registerDto,CancellationToken ct = default);
        Task<Result<IEnumerable<string>>> GetRolesAsync(string email);

        Task<Result<AddressDto>> GetAddressesByEmailAsync (string email,CancellationToken ct = default);
        Task<Result<AddressDto>> UpdateAddressesByEmailAsync (string email,AddressDto addressDto,CancellationToken ct = default);

        Task<Result<bool>> EmailExistsAsync(string email,CancellationToken ct = default);

    }
}
