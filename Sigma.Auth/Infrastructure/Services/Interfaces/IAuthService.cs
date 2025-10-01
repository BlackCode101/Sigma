using Microsoft.AspNetCore.Identity;
using Sigma.Auth.Application.DTOs;
using Sigma.Auth.Infrastructure.Data.Models;

namespace Sigma.Auth.Infrastructure.Services.Interfaces
{
    public interface IAuthService
    {
        Task<(LoginResponseDto? Response, IEnumerable<IdentityError>? Errors)> Register(RegisterDto registerDto);
        Task<(LoginResponseDto? Response, IEnumerable<IdentityError>? Errors)> Login(LoginDto loginDto);
        Task<bool> UserExists(string username);
        Task<IdentityResult> AddUserToRole(string userName, string role);
        Task<UserDto?> GetUserByUserNameAsync(string userName);
        Task<IEnumerable<string>> GetUserRoles(AppUser user);
        Task<IEnumerable<UserDetailsDto>> GetAllUsers(QueryDTO queryDTO);
        Task<UserDetailsDto?> GetUserById(string Id);
        Task<int> UpdateUser(UpdateUserDto userDto);
    }
}
