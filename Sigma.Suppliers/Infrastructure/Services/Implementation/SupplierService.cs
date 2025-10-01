using AutoMapper;
using Sigma.Suppliers.Application.DTOs;
using Sigma.Suppliers.Infrastructure.Data.Models;
using Sigma.Suppliers.Infrastructure.Repository.Interfaces;
using Sigma.Suppliers.Infrastructure.Services.Interfaces;

namespace Sigma.Suppliers.Infrastructure.Services.Implementation
{
    public class SupplierService : ISupplierService
    {
        private ISupplierRepository _supplierRepository;
        IMapper _mapper;

        public SupplierService(ISupplierRepository supplierRepository, IMapper mapper)
        {
            _supplierRepository = supplierRepository;
            _mapper = mapper;
        }

        public async Task<int> Create(AddSupplierDTO s)
        {
            var sup = _mapper.Map<Supplier>(s);
            return await _supplierRepository.Create(sup);
        }

        public async Task<int> Update(UpdateSupplierDTO supDto)
        {
            var supDb = await _getSupplierById(supDto.Id);
            if (supDb == null)
            {
                return 0;
            }
            _mapper.Map(supDto, supDb);
            return await _supplierRepository.Update(supDb);
        }
        public async Task<int> Delete(int id)
        {
            return await _supplierRepository.Delete(id);
        }

        public async Task<List<SupplierDetailsDTO>> GetAllSuppliers()
        {
            var supList = await _supplierRepository.GetAllSuppliers();

            return _mapper.Map<List<SupplierDetailsDTO>>(supList);

            //var list = supList.Select(s => new SupplierDetailsDTO
            //{
            //    Id = s.Id,
            //    Name = s.Name,
            //    Description = s.Description,
            //    Address = s.Address,
            //    Country = s.Country,
            //    City = s.City,
            //    PostalCode = s.PostalCode,
            //    Details = s.Details,
            //    Region = s.Region,
            //}).ToList();
        }

        public async Task<List<SupplierBasicDetailsDTO>> GetAllSuppliersBasic()
        {
            var supList = await _supplierRepository.GetAllSuppliersBasic();

            return _mapper.Map<List<SupplierBasicDetailsDTO>>(supList);
        }

        private async Task<Supplier?> _getSupplierById(int id)
        {
            return await _supplierRepository.GetSupplierById(id);
        }

        public async Task<SupplierDetailsDTO?> GetSupplierById(int id)
        {
            var sup = await _supplierRepository.GetSupplierById(id);
            return _mapper.Map<SupplierDetailsDTO>(sup);
        }

        public async Task<List<SupplierBasicDetailsDTO>> GetSuppliersByIdsBasicAsync(IEnumerable<int> ids)
        {
            var suppliers = await _supplierRepository.GetSuppliersByIdsAsync(ids);
            return _mapper.Map<List<SupplierBasicDetailsDTO>>(suppliers);
        }

        public async Task<List<SupplierDetailsDTO>> GetSuppliersByIdsAsync(IEnumerable<int> ids)
        {
            var suppliers = await _supplierRepository.GetSuppliersByIdsAsync(ids);
            return _mapper.Map<List<SupplierDetailsDTO>>(suppliers);
        }
    }
}
