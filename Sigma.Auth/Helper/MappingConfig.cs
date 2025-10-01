using AutoMapper;
using Sigma.Auth.Application.DTOs;
using Sigma.Auth.Infrastructure.Data.Models;


namespace Sigma.Auth.Helper
{
    public class MappingConfig : Profile
    {
        public MappingConfig()
        {
            CreateMap<RegisterDto, AppUser>();
            CreateMap<UpdateUserDto, AppUser>();
            CreateMap<LoginDto, AppUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName));
            CreateMap<AppUser, UserDetailsDto>();
            CreateMap<UserDto, AppUser>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
               .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
               .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
               .ForMember(dest => dest.KnownAs, opt => opt.MapFrom(src => src.KnownAs)).ReverseMap();
        }
    }
}
