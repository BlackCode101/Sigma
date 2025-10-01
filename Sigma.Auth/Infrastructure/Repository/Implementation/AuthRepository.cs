using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Sigma.Auth.Application.DTOs;
using Sigma.Auth.Infrastructure.Data.Models;
using Sigma.Auth.Infrastructure.Data.SQL;
using Sigma.Auth.Infrastructure.Repository.Interfaces;
using Sigma.Auth.Infrastructure.Services.Implementation;
using Sigma.Auth.Infrastructure.Services.Interfaces;

namespace Sigma.Auth.Infrastructure.Repository.Implementation
{
    public class AuthRepository : IAuthRepository
    {
        private AppDbContext _appDbContext;
        private UserManager<AppUser> _userManager;
        private IMapper _mapper;


        public AuthRepository(AppDbContext appDbContext, UserManager<AppUser> userManager, IMapper mapper)
        {
            _appDbContext = appDbContext;
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<(bool Response, IEnumerable<IdentityError>? Errors)> Register(AppUser appUser, string password, string role)
        {
            try
            {
                var result = await _userManager.CreateAsync(appUser, password);

                if (!result.Succeeded)
                {
                    return (false, result.Errors);
                }

                var roleResult = await AddUserToRole(appUser, role);

                if (!roleResult.Succeeded)
                {
                    return (false, roleResult.Errors);
                }

                return (true, null);

            }
            catch (Exception ex)
            {
                return (false, new List<IdentityError>
                {
                    new IdentityError { Description = ex.Message }
                });
            }
        }

        public async Task<(bool Response, IEnumerable<IdentityError>? Errors)> Login(AppUser appUser, string password)
        {
            try
            {
                var result = await _userManager.CheckPasswordAsync(appUser, password);
                if (!result)
                {
                    return (false, new List<IdentityError> { new IdentityError { Description = "Invalid password" } });
                }
                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, new List<IdentityError>
                {
                    new IdentityError { Description = ex.Message }
                });
            }
        }

        public async Task<bool> UserExists(string username)
        {
            return await _appDbContext.AppUsers.AnyAsync(u => u.UserName == username.ToLower());
        }

        public async Task<IdentityResult> AddUserToRole(AppUser user, string role)
        {
            return await _userManager.AddToRoleAsync(user, role);
        }

        public async Task<AppUser?> GetUserByUserNameAsync(string userName)
        {
            return await _userManager.FindByNameAsync(userName);
        }

        public async Task<IEnumerable<string>> GetUserRoles(AppUser user)
        {
            return await _userManager.GetRolesAsync(user);
        }

        public async Task<IEnumerable<AppUser>> GetAllUsers(int pageIndex, int pageSize, string q)
        {
            var query = _appDbContext.AppUsers.AsQueryable();
            if (!string.IsNullOrEmpty(q.Trim()))
            {
                query = query.Where(u =>
                EF.Functions.Like(u.UserName, $"%{q}%") ||
                EF.Functions.Like(u.KnownAs, $"%{q}%"));
            }

            return await query.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<AppUser?> GetUserById(string Id)
        {
            return await _appDbContext.AppUsers.FindAsync(Id);
        }

        public async Task<int> UpdateUser(AppUser user, string newRole)
        {
            //remove Previous roles
            if (!await _userManager.IsInRoleAsync(user, newRole))
            {
                var roles = await GetUserRoles(user);
                var roleResult = await _userManager.RemoveFromRolesAsync(user, roles);

                if (!roleResult.Succeeded)
                {
                    return 0;
                }
                await AddUserToRole(user, newRole);
            }

            _appDbContext.Entry(user).State = EntityState.Modified;
            int upVal = await _appDbContext.SaveChangesAsync();

            if (upVal <= 0)
            {
                return 0;
            }
            else
            {
                return upVal;
            }
        }

    }
}
