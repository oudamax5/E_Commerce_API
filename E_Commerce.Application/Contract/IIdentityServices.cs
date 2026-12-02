

using E_Commerce.Application.Common;
using E_Commerce.Application.Dtos.Identity;

namespace E_Commerce.Application.Contract;

public interface IIdentityServices
{
    Task<Result<IdentityUserResult>> FindEmailAsync(string Email);
    Task<Result<bool>> CheckPasswordAsync(string Email,string Password);
    Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDto registerDto);
    Task<Result<IReadOnlyList<string>>> GetUserRoles(string Email);
    Task<Result<bool>> EmailExistAsync(string email);
    Task<Result<AddressDto>> GetUserAddressByEmailAsync(string email);
    Task<Result<AddressDto>> UpdateOrInsertUserAddressAsync(string email,AddressDto addressDto);

}
