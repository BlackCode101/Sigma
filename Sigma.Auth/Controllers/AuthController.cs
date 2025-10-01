using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query;
using Sigma.Auth.Application.DTOs;
using Sigma.Auth.Infrastructure.Services.Interfaces;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Sigma.Auth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            if (string.IsNullOrEmpty(registerDto.UserName.Trim()))
            {
                return BadRequest("Username can't be empty");
            }

            if (string.IsNullOrEmpty(registerDto.Password.Trim()))
            {
                return BadRequest("Password can't be empty");
            }

            if (await _authService.UserExists(registerDto.UserName))
            {
                return BadRequest("Username is taken");
            }

            var (result, errors) = await _authService.Register(registerDto);

            if (result == null)
            {
                return BadRequest(new APIResponse<string>
                {
                    Data = string.Join(", ", errors.Select(e => e.Description)),
                    Success = false,
                    Message = "User registration failed",
                    TotalCount = 0
                });
            }

            return Ok(new APIResponse<LoginResponseDto>
            {
                Data = result,
                Success = true,
                Message = "Success",
                TotalCount = 1
            });
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            if (string.IsNullOrEmpty(loginDto.UserName.Trim()))
            {
                return BadRequest("Username can't be empty");
            }

            if (string.IsNullOrEmpty(loginDto.Password.Trim()))
            {
                return BadRequest("Password can't be empty");
            }

            var (result, errors) = await _authService.Login(loginDto);

            if (result == null)
            {
                return BadRequest(new APIResponse<string>
                {
                    Data = string.Join(", ", errors.Select(e => e.Description)),
                    Success = false,
                    Message = "User login failed",
                    TotalCount = 0
                });
            }

            return Ok(new APIResponse<LoginResponseDto>
            {
                Data = result,
                Success = true,
                Message = "Success",
                TotalCount = 1
            });
        }

        [HttpGet("GetUserByUserName")]
        public async Task<IActionResult> GetUserByUserName(string username)
        {
            var result = await _authService.GetUserByUserNameAsync(username);
            if (result == null)
            {
                return BadRequest(new APIResponse<UserDto>
                {
                    Data = null,
                    Message = "User not found.",
                    TotalCount = 0,
                    Success = false
                });
            }
            else
            {
                return Ok(new APIResponse<UserDto>
                {
                    Data = result,
                    Success = true,
                    Message = "User data.",
                    TotalCount = 1
                });
            }
        }

        [HttpPost("GetUserById/{Id}")]
        public async Task<IActionResult> GetUserById(string Id)
        {
            var user = await _authService.GetUserById(Id);

            if (user == null)
            {
                return BadRequest(new APIResponse<string>
                {
                    Data = "",
                    Success = false,
                    Message = "User not found.",
                    TotalCount = 0
                });
            }

            return Ok(new APIResponse<UserDetailsDto>
            {
                Data = user,
                Success = true,
                Message = "Success",
                TotalCount = 1
            });
        }

        [HttpPost("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers(QueryDTO queryDTO)
        {
            var usersList = await _authService.GetAllUsers(queryDTO);

            if (usersList == null)
            {
                return BadRequest(new APIResponse<string>
                {
                    Data = "",
                    Success = false,
                    Message = "Users could not be retreived.",
                    TotalCount = 0
                });
            }

            return Ok(new APIResponse<IEnumerable<UserDetailsDto>>
            {
                Data = usersList,
                Success = true,
                Message = "Success",
                TotalCount = 1
            });
        }

        [HttpPut("UpdateUser")]
        public async Task<IActionResult> UpdateUser(UpdateUserDto updateUserDto)
        {
            var result = await _authService.UpdateUser(updateUserDto);

            if (result <= 0)
            {
                return BadRequest(new APIResponse<string>
                {
                    Data = "",
                    Success = false,
                    Message = "Users could not be updated.",
                    TotalCount = 0
                });
            }

            return Ok(new APIResponse<int>
            {
                Data = result,
                Success = true,
                Message = "Success",
                TotalCount = 1
            });
        }
    }
}
