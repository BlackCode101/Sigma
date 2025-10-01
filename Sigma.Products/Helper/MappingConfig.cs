using AutoMapper;
using Sigma.Contracts;
using Sigma.Products.Application.DTOs;
using Sigma.Products.Infrastructure.Data.Models;

namespace Sigma.Products.Helper
{
    public class MappingConfig : Profile
    {
        public MappingConfig()
        {
            CreateMap<AddProductDTO, Product>();   
            CreateMap<UpdateProductDTO, Product>();  
            CreateMap<Product, ProductDetailsDTO>().ReverseMap();
            CreateMap<Product, ProductShortDetaisDTO>().ReverseMap();
        }
    }
}
