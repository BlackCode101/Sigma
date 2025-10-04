using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Sigma.Auth.Application.DTOs;
using Sigma.Auth.Infrastructure.Data.Models;
using Sigma.Auth.Infrastructure.Repository.Interfaces;
using Sigma.Auth.Infrastructure.Services.Interfaces;
using Sigma.Auth.Services.RabbitMQSender;
using System.Net;

namespace Sigma.Auth.Infrastructure.Services.Implementation
{
    public class AuthService : IAuthService
    {
        private IAuthRepository _authRepository;
        private IMapper _mapper;
        private ITokenService _tokenService;
        private readonly IConfiguration _configuration;
        private readonly IRabbitMQAuthMessageSender _rabbitMQAuthMessageBus;

        public AuthService(IAuthRepository authRepository, IMapper mapper, ITokenService tokenService, IConfiguration configuration, IRabbitMQAuthMessageSender rabbitMQAuthMessageBus)
        {
            _authRepository = authRepository;
            _mapper = mapper;
            _tokenService = tokenService;
            _rabbitMQAuthMessageBus = rabbitMQAuthMessageBus;
            _configuration = configuration;
        }

        public async Task<(LoginResponseDto? Response, IEnumerable<IdentityError>? Errors)> Register(RegisterDto registerDto)
        {
            var appUser = _mapper.Map<AppUser>(registerDto);
            appUser.UserName = registerDto.UserName;


            var (success, responseError) = await _authRepository.Register(appUser, registerDto.Password, registerDto.Role);
            if (success)
            {
                var roles = await _authRepository.GetUserRoles(appUser);
                var userDto = _mapper.Map<UserDto>(appUser);

                LoginResponseDto loginResponseDto = new LoginResponseDto()
                {
                    User = userDto,
                    Token = _tokenService.CreateToken(appUser, roles) ?? ""
                };

                try
                {
                    //RabbitMQ
                    string queueName = _configuration.GetValue<string>("TopicAndQueueNames:NewUserQueue")!;
                    await _rabbitMQAuthMessageBus.SendMessage(registerDto.Email, queueName);
                }
                catch
                {
                }

                return (loginResponseDto, null);
            }
            else
            {
                return (null, responseError);
            }
        }

        public async Task<(LoginResponseDto? Response, IEnumerable<IdentityError>? Errors)> Login(LoginDto loginDto)
        {
            var appUser = await _authRepository.GetUserByUserNameAsync(loginDto.UserName);

            if (appUser == null)
            {
                return (null, new List<IdentityError>
                {
                    new IdentityError { Description = "Username not found." }
                });
            }

            var loginResponse = await _authRepository.Login(appUser, loginDto.Password);

            if (loginResponse.Response)
            {
                var userDto = _mapper.Map<UserDto>(appUser);
                IEnumerable<string> roles = await _authRepository.GetUserRoles(appUser);

                LoginResponseDto loginResponseDto = new LoginResponseDto()
                {
                    User = userDto,
                    Token = _tokenService.CreateToken(appUser, roles) ?? ""
                };
                return (loginResponseDto, null);
            }
            else
            {
                return (null, loginResponse.Errors);
            }
        }

        public async Task<bool> UserExists(string username)
        {
            return await _authRepository.UserExists(username);
        }

        public async Task<IdentityResult> AddUserToRole(string userName, string role)
        {
            var user = await _authRepository.GetUserByUserNameAsync(userName);
            if (user == null)
            {
                return IdentityResult.Failed(new IdentityError { Description = "User not found" });
            }
            return await _authRepository.AddUserToRole(user, role);
        }

        public async Task<UserDto?> GetUserByUserNameAsync(string userName)
        {
            var user = await _authRepository.GetUserByUserNameAsync(userName);
            return _mapper.Map<UserDto>(user);
        }

        public async Task<IEnumerable<string>> GetUserRoles(AppUser user)
        {
            return await _authRepository.GetUserRoles(user);
        }

        public async Task<IEnumerable<UserDetailsDto>> GetAllUsers(QueryDTO queryDTO)
        {
            var users = await _authRepository.GetAllUsers(queryDTO.pageIndex, queryDTO.pageSize, queryDTO.q);
            return _mapper.Map<IEnumerable<UserDetailsDto>>(users);
        }

        public async Task<UserDetailsDto?> GetUserById(string Id)
        {
            var user = await _authRepository.GetUserById(Id);
            return _mapper.Map<UserDetailsDto>(user);
        }

        public async Task<int> UpdateUser(UpdateUserDto userDto)
        {
            var userDb = await _authRepository.GetUserById(userDto.Id);
            if (userDb == null)
            {
                return 0;
            }
            _mapper.Map(userDto, userDb);
            return await _authRepository.UpdateUser(userDb, userDto.Role);
        }
    }
}
