using EcommerceAPP.Application.Common;
using EcommerceAPP.Application.Contracts;
using EcommerceAPP.Application.DTO_s.Identity;
using EcommerceAPP.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPP.Application.Services
{
    public class IdentityServices : IIdentityServices
    {

        private readonly UserManager<ApplicationUser> userManager;

        public IdentityServices(UserManager<ApplicationUser> userManager)
        {
            this.userManager = userManager;
        }


        public async Task<Result<IdentityuserResult>> FindByEmailAsync(string email, CancellationToken ct = default)
        {
            var user = await userManager.FindByEmailAsync(email);

            if (user is null)
            {
                return Result<IdentityuserResult>.Fail(Error.NotFound("User Not Found "));
            }

            else
            {
                return Result<IdentityuserResult>.Ok(new IdentityuserResult(user.Id, user.Email, user.UserName, user.DisplayName));
            }
        }



        public async Task<Result<bool>> CheckPasswordAsync(string email, string password, CancellationToken ct = default)
        {
            var user = await userManager.FindByEmailAsync(email);

            if (user is null)
            {
                return Result<bool>.Fail(Error.NotFound("User Not Found "));
            }

            var isvalid = await userManager.CheckPasswordAsync(user, password);

            return Result<bool>.Ok(isvalid);
        }



        public async Task<Result<IdentityuserResult>> CreateUser(RegisterDto registerDto, CancellationToken ct = default)
        {
            var user = new ApplicationUser {
                UserName = registerDto.UserName,
                Email = registerDto.Email,
                PhoneNumber = registerDto.PhoneNumber,
                DisplayName = registerDto.DisplayName
            };

            var result = await userManager.CreateAsync(user, registerDto.Password);

            if (!result.Succeeded)
            {
                var error = result.Errors.Select(e => new Error(e.Code, e.Description).ToString());
            }
            return Result<IdentityuserResult>.Ok(new IdentityuserResult(user.Id, user.Email, user.UserName, user.DisplayName));


        }

        public async Task<Result<IEnumerable<string>>> GetRolesAsync(string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is null)
            {
                return Result< IEnumerable<string>>.Fail(Error.NotFound("User Not Found "));
            }

            var roles = await userManager.GetRolesAsync(user);

            return Result<IEnumerable<string>>.Ok(roles);   

        }

        public async Task<Result<AddressDto>> GetAddressesByEmailAsync(string email, CancellationToken ct = default)
        {
            var user = await userManager.Users.Include(u => u.Address).FirstOrDefaultAsync(u=>u.Email==email,ct);

            if (user is null)
            {
                return Result<AddressDto>.Fail(Error.NotFound("User Not Found "));
            }

            if (user.Address is null)
            {
                return Result<AddressDto>.Fail(Error.NotFound("Address Not Found "));
            }

            return Result<AddressDto>.Ok(new AddressDto()
            {
                FirstName = user.Address.FirstNAme,
                LastName = user.Address.LastName,
                Street = user.Address.Street,
                City = user.Address.City,
                Country = user.Address.Countery,
            });

        }
        

        public async Task<Result<AddressDto>> UpdateAddressesByEmailAsync(string email, AddressDto addressDto, CancellationToken ct = default)
        {
            var user = await userManager.Users.Include(u => u.Address).FirstOrDefaultAsync(u=>u.Email==email,ct);
            if (user is null)
            {
                return Result<AddressDto>.Fail(Error.NotFound("User Not Found "));
            }

            if (user.Address is null)
            {
                user.Address = new Address()
                {
                    FirstNAme = addressDto.FirstName,   
                    LastName = addressDto.LastName, 
                    Street = addressDto.Street, 
                    City = addressDto.City, 
                    Countery = addressDto.Country,   
                };             
            }

            else
            {
                user.Address.FirstNAme = addressDto.FirstName;
                user.Address.LastName = addressDto.LastName;
                user.Address.Street = addressDto.Street;
                user.Address.City = addressDto.City;
                user.Address.Countery = addressDto.Country; 
            }

            var result = await userManager.UpdateAsync(user);

            if (!result.Succeeded)
                return Result<AddressDto>.Fail(Error.Failer("Can Not Update User Address "));


            return Result<AddressDto>.Ok(addressDto);   
        }

        public async Task<Result<bool>> EmailExistsAsync(string email, CancellationToken ct = default)
        {
            return await userManager.FindByEmailAsync(email) is not null ; 
        }
    }
         
}
