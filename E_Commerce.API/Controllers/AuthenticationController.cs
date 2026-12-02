using E_Commerce.Application.Contract;
using E_Commerce.Application.Dtos.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.API.Controllers;

    public class AuthenticationController : ApiBaseController
    {
    private readonly IAuthenticationServices authenticationServices;

    public AuthenticationController(IAuthenticationServices authenticationServices)
    {
        this.authenticationServices = authenticationServices;
    }
    [HttpPost("Login")]
    public async Task<ActionResult<UserDto>> Login (LoginDto loginDto)
    {
        return ToActionResult(await authenticationServices.LoginAsync(loginDto));
    }
    [HttpPost("Register")]
    public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
    {
        return ToActionResult(await authenticationServices.RegisterAsync(registerDto));
    }
    [HttpGet("emailExist")]
    public async Task<ActionResult<bool>> CheckEmail(string email)
    {
        return ToActionResult(await authenticationServices.CheckEmailExistAsync(email));
    }
    [Authorize]
    [HttpGet("currrentUser")]
    public async Task<ActionResult<UserDto>> GetCurrrentUser()
    {
        return ToActionResult(await authenticationServices.GetCurrrentUserAsync(GetEmailFromToken()));
    }
    [Authorize]
    [HttpGet("Address")]
    public async Task<ActionResult<AddressDto>> GetCurrrentUserAddress()
    {
        return ToActionResult(await authenticationServices.GetUserAddressAsync(GetEmailFromToken()));
    }
    [Authorize]
    [HttpPut("Address")]
    public async Task<ActionResult<AddressDto>> UpdateUserAddress( AddressDto address)
    {
        return ToActionResult(await authenticationServices.UpSertUserAddressAsync(GetEmailFromToken(),address));
    }
}

