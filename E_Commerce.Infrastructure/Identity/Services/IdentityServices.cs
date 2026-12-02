
using E_Commerce.Application.Common;
using E_Commerce.Application.Contract;
using E_Commerce.Application.Dtos.Identity;
using E_Commerce.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Identity.Services
{
    public class IdentityServices : IIdentityServices
    {
        private readonly UserManager<ApplicationUser> userManager;

        public IdentityServices(UserManager<ApplicationUser> userManager)
        {
            this.userManager = userManager;
        }
        public async Task<Result<bool>> CheckPasswordAsync(string Email, string Password)
        {
           var user = await userManager.FindByEmailAsync(Email);
            if (user == null)
                return Result<bool>.Fail(Error.NotFound("User Not Found", $"User With Email{Email} Not Found"));
            else
                return await userManager.CheckPasswordAsync(user, Password);
        }

        public async Task<Result<IdentityUserResult>> FindEmailAsync(string Email)
        {
            var user = await userManager.FindByEmailAsync(Email);
            if (user == null)
                return Result<IdentityUserResult>.Fail(Error.NotFound("User Not Found", $"User With Email{Email} Not Found"));
            else
                return Result<IdentityUserResult>.OK(new IdentityUserResult(user.Id, user.DisplayName, user.Email, user.UserName));
        }
        public async Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDto registerDto)
        {
            var user = new ApplicationUser()
            {
                Email = registerDto.Email,
                DisplayName = registerDto.DisplayName,
                PhoneNumber = registerDto.PhoneNumber,
                UserName = registerDto.UserName
            };
            var result = await userManager.CreateAsync(user,registerDto.Password);
            if (!result.Succeeded)
            {
                var Errors = result.Errors.Select(e => new Error(e.Code, e.Description, ErrorType.Conflict)).ToList();
                return Result<IdentityUserResult>.Fail(Errors);
            }
            return Result<IdentityUserResult>.OK(new IdentityUserResult(user.Id,user.DisplayName,user.Email,user.UserName));
        }

        public async Task<Result<IReadOnlyList<string>>> GetUserRoles(string Email)
        {
            var user = await userManager.FindByEmailAsync(Email);
            if (user == null)
                return Result<IReadOnlyList<string>>.Fail(Error.NotFound("User Not Found", $"User With Email{Email} Not Found"));
            var roles = await userManager.GetRolesAsync(user);
            return roles.ToList();
        }

        public async Task<Result<bool>> EmailExistAsync(string email)
        {
            return await userManager.FindByEmailAsync(email) is not null;
        }

        public async Task<Result<AddressDto>> GetUserAddressByEmailAsync(string email)
        {
            var user = await userManager.Users.Include(x => x.Address).FirstOrDefaultAsync(e => e.Email == email);
            if(user?.Address == null)
                return Result<AddressDto>.Fail(Error.NotFound("User Not Found", $"User With Email{email} Not Found"));
            var address = user.Address;
            return new AddressDto()
            {
                City = address.City,
                Country = address.Country,
                FirstName = address.FirstName,
                LastName = address.LastName,
                Street = address.Street,
            };
        }

        public async Task<Result<AddressDto>> UpdateOrInsertUserAddressAsync(string email, AddressDto addressDto)
        {
            var user = await userManager.Users.Include(x => x.Address).FirstOrDefaultAsync(e => e.Email == email);
            if (user?.Address == null)
            {
                user.Address = new Address()
                {
                    City = addressDto.City,
                    Country = addressDto.Country,
                    FirstName = addressDto.FirstName,
                    LastName = addressDto.LastName,
                    Street = addressDto.Street,
                };
            }
            else
            {
                user.Address.City = addressDto.City;
                user.Address.Country = addressDto.Country;
                user.Address.FirstName = addressDto.FirstName;
                user.Address.LastName = addressDto.LastName;
                user.Address.Street = addressDto.Street;
            }
            var result = await userManager.UpdateAsync(user);
            if (result.Succeeded)
                return addressDto;
            else
                return Result<AddressDto>.Fail(Error.Failure("UpadteOrInsertAddress.Failure", string.Join(',', result.Errors)));

        }
    }
}
