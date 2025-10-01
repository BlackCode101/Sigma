using Microsoft.AspNetCore.Identity;
using Sigma.Auth.Application.DTOs;
using Sigma.Auth.Infrastructure.Data.Models;

namespace Sigma.Auth.Infrastructure.Repository.Interfaces
{
    public interface IAuthRepository
    {
        Task<(bool Response, IEnumerable<IdentityError>? Errors)> Register(AppUser appUser, string password,string role);
        Task<(bool Response, IEnumerable<IdentityError>? Errors)> Login(AppUser appUser, string password);
        Task<bool> UserExists(string username);
        Task<IdentityResult> AddUserToRole(AppUser user, string role);
        Task<AppUser?> GetUserByUserNameAsync(string userName);
        Task<IEnumerable<string>> GetUserRoles(AppUser user);
        Task<IEnumerable<AppUser>> GetAllUsers(int pageIndex, int pageSize, string q);
        Task<AppUser?> GetUserById(string Id);
        Task<int> UpdateUser(AppUser user,string role);
    }
}
