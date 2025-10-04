using AutoMapper;
using Sigma.Orders.Infrastructure.Data.Models;
using Sigma.Orders.Application.DTOs;
using Sigma.Contracts;

namespace Sigma.Orders.Helper
{
    public class MappingConfig : Profile
    {
        public MappingConfig()
        {
            CreateMap<AddOrderDTO, Order>().ReverseMap();
            CreateMap<OrderDTO, Order>().ReverseMap();
            CreateMap<UpdateOrderDTO, Order>().ReverseMap();
        }
    }
}
