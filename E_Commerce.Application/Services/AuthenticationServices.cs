

using E_Commerce.Application.Common;
using E_Commerce.Application.Contract;
using E_Commerce.Application.Dtos.Identity;

namespace E_Commerce.Application.Services;

public class AuthenticationServices : IAuthenticationServices
{
    private readonly IIdentityServices identityServices;
    private readonly ITokenServices tokenServices;

    public AuthenticationServices(IIdentityServices identityServices,ITokenServices tokenServices)
    {
        this.identityServices = identityServices;
        this.tokenServices = tokenServices;
    }

    public async Task<Result<UserDto>> LoginAsync(LoginDto loginDto)
    {
        var UserResult = await identityServices.FindEmailAsync(loginDto.Email);
        if (!UserResult.IsSuccess)
            return Result<UserDto>.Fail(UserResult.Errors);
        var PasswordResult = await identityServices.CheckPasswordAsync(loginDto.Email, loginDto.Password);
        if (!PasswordResult.IsSuccess)
            return Result<UserDto>.Fail(PasswordResult.Errors);
        if(!PasswordResult.data)
            return Result<UserDto>.Fail(Error.UnAuthrized("Invalid Email Or Password"));

        var user = UserResult.data;
        var roles = await identityServices.GetUserRoles(user.Email);
        var token = tokenServices.CreateToken(user.Id, user.UserName, user.Email, roles.data);


        return new UserDto()
        {
            Email = loginDto.Email,
            DisplayName = UserResult.data.DisplayName,
            Token = token
        };
    }

    public async Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto)
    {
        var userResult = await identityServices.CreateUserAsync(registerDto);
        if (!userResult.IsSuccess)
        {
            return Result<UserDto>.Fail(userResult.Errors);
        }

        var user = userResult.data;
        var roles = await identityServices.GetUserRoles(user.Email);
        var token = tokenServices.CreateToken(user.Id, user.UserName, user.Email, roles.data);

        return Result<UserDto>.OK(new UserDto
        {
            DisplayName = userResult.data.DisplayName,
            Email = userResult.data.Email,
            Token = token
        });

    }
    public async Task<Result<bool>> CheckEmailExistAsync(string email)
    {
        return await identityServices.EmailExistAsync(email);
    }

    public async Task<Result<UserDto>> GetCurrrentUserAsync(string email)
    {
        var UserResult = await identityServices.FindEmailAsync(email);
        var user = UserResult.data;
        var roles = await identityServices.GetUserRoles(user.Email);
        var Token = tokenServices.CreateToken(user.Id, user.UserName, user.Email, roles.data);
        return new UserDto()
        {
            Email = email,
            DisplayName = user.DisplayName,
            Token = Token
        };

    }

    public async Task<Result<AddressDto>> GetUserAddressAsync(string email)
    {
       return await identityServices.GetUserAddressByEmailAsync(email);
    }

    public async Task<Result<AddressDto>> UpSertUserAddressAsync(string email, AddressDto addressDto)
    {
        return await identityServices.UpdateOrInsertUserAddressAsync(email, addressDto);
    }
}
