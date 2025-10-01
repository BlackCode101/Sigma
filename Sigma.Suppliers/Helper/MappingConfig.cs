using AutoMapper;
using Sigma.Suppliers.Application.DTOs;
using Sigma.Suppliers.Infrastructure.Data.Models;

namespace Sigma.Suppliers.Helper
{
    public class MappingConfig : Profile
    {
        public MappingConfig()
        {
            CreateMap<AddSupplierDTO, Supplier>();   
            CreateMap<UpdateSupplierDTO, Supplier>();  
            CreateMap<Supplier, SupplierBasicDetailsDTO>();
            CreateMap<Supplier, SupplierDetailsDTO>();
        }
    }
}
