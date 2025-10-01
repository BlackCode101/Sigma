using AutoMapper;
using Sigma.Contracts;
using Sigma.ShoppingCart.Application.DTOs;
using Sigma.ShoppingCart.Infrastructure.Data.Models;

namespace Sigma.ShoppingCart.Helper
{
    public class MappingConfig : Profile
    {
        public MappingConfig()
        {
            CreateMap<CartHearder, CartHeaderDto>().ReverseMap();
            CreateMap<CartDetails, CartDetailsDto>().ReverseMap();
            CreateMap<CartDetails, CartDetailsWithProductDto>().ReverseMap();
        }
    }
}
