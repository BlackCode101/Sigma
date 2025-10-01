using Sigma.Auth.Infrastructure.Data.Models;
using Sigma.Auth.Infrastructure.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Sigma.Auth.Infrastructure.Services.Implementation
{
    public class TokenService : ITokenService
    {
        private readonly JWTOptions _jwtOptions;
         
        public TokenService(IOptions<JWTOptions> jwtOptions)
        {
            _jwtOptions = jwtOptions.Value;
             
        }

        public string? CreateToken(AppUser appUser, IEnumerable<string> roles)
        {
            try
            {
                var claimList = new List<Claim>()
                {
                    new Claim(JwtRegisteredClaimNames.NameId, appUser.Id.ToString()),
                    new Claim(JwtRegisteredClaimNames.UniqueName, appUser.UserName!.ToString()),
                    new Claim(JwtRegisteredClaimNames.Email,appUser.Email!.ToString()),
                };

                claimList.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

                var key = Encoding.ASCII.GetBytes(_jwtOptions.Secret);
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Audience = _jwtOptions.Audience,
                    Issuer = _jwtOptions.Issuer,
                    Subject = new ClaimsIdentity(claimList),
                    Expires = DateTime.UtcNow.AddDays(1),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha512Signature)
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                var token = tokenHandler.CreateToken(tokenDescriptor);
                return tokenHandler.WriteToken(token);
            }
            catch (Exception ex)
            {
                return "";
            }
        }
    }
}
