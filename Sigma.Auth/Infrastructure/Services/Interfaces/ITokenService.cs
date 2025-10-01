using Microsoft.AspNetCore.Identity;
using Sigma.Auth.Infrastructure.Data.Models;

namespace Sigma.Auth.Infrastructure.Services.Interfaces
{
    public interface ITokenService
    {
        string? CreateToken(AppUser appuser, IEnumerable<string> roles);
    }
}
