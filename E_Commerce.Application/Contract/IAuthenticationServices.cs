

using E_Commerce.Application.Common;
using E_Commerce.Application.Dtos.Identity;

namespace E_Commerce.Application.Contract;

public interface IAuthenticationServices
{
    
    Task<Result<UserDto>> LoginAsync(LoginDto loginDto);
    Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto);
    Task<Result<bool>> CheckEmailExistAsync(string email);
    Task<Result<UserDto>> GetCurrrentUserAsync(string email);
    Task<Result<AddressDto>> GetUserAddressAsync(string email);
    Task<Result<AddressDto>> UpSertUserAddressAsync(string email, AddressDto addressDto);
}
