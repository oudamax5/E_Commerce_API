
using E_Commerce.Application.Contract;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace E_Commerce.Infrastructure.Identity.Services
{
    public class TokenServices : ITokenServices
    {
        private readonly JwtSetting jwtSetting;
        public TokenServices(IOptions<JwtSetting> options)
        {
            jwtSetting = options.Value;
        }
        public string CreateToken(string userId, string userName, string email, IReadOnlyList<string> Role)
        {
            var Claims = new List<Claim>()
           {
               new Claim(ClaimTypes.NameIdentifier,userId),
               new Claim(ClaimTypes.Email,email),
               new Claim(ClaimTypes.Name,userName),
           };
            Claims.AddRange(Role.Select(r => new Claim(ClaimTypes.Role, r)));
            var SecKey = jwtSetting.SecretKey;
            if (string.IsNullOrEmpty(SecKey))
                throw new InvalidOperationException("Jwt Secret Key Is Missing");
            if(SecKey.Length < 32)
                throw new InvalidOperationException("Jwt Secret Key To Short");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecKey));

            var Credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: jwtSetting.Issure,
                audience: jwtSetting.Audience,
                claims: Claims,
                expires: DateTime.UtcNow.AddMinutes(jwtSetting.ExpirationMinutes),
                signingCredentials : Credentials

                );
            return new JwtSecurityTokenHandler().WriteToken(token); 
          
               
           

        }
    }
    public class JwtSetting
    {
        public string SecretKey { get; set; } = default!;
        public string Issure { get; set; } = default!;
        public string Audience { get; set; } = default!;
        public int ExpirationMinutes { get; set; } 
    }
}
