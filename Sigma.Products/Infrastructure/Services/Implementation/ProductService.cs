using AutoMapper;
using Sigma.Contracts;
using Sigma.Products.Application.DTOs;
using Sigma.Products.Infrastructure.Data.Models;
using Sigma.Products.Infrastructure.Repository.Interfaces;
using Sigma.Products.Infrastructure.Services.Interfaces;

namespace Sigma.Products.Infrastructure.Services.Implementation
{
    public class ProductService : IProductService
    {
        private IProductRepository _productRepo;
        private IMapper _mapper;
        private readonly ISupplierClient _supplierClient;
        public ProductService(IProductRepository productRepo, IMapper mapper, ISupplierClient supplierClient)
        {
            _productRepo = productRepo;
            _mapper = mapper;
            _supplierClient = supplierClient;
        }

        public async Task<int> Create(AddProductDTO prodDto)
        {
            Product prod = _mapper.Map<Product>(prodDto);
            return await _productRepo.Create(prod);
        }

        public async Task<int> Update(UpdateProductDTO prodDto)
        {
            var prodDb = await _getProductById(prodDto.Id);

            if (prodDb == null)
            {
                return 0;
            }

            // Map onto the existing entity (keeps EF tracking)
            _mapper.Map(prodDto, prodDb);
            prodDb.Updated = DateTime.UtcNow;
            return await _productRepo.Update(prodDb);
        }

        public async Task<int> Delete(int id)
        {
            return await _productRepo.Delete(id);
        }

        public async Task<ProductDetailsDTO?> GetProductById(int id)
        {
            var prod = await _productRepo.GetProductById(id);
            if (prod != null)
            {
                var dtoList = _mapper.Map<ProductDetailsDTO>(prod);

                var supplier = await _supplierClient.GetSupplierByIdBasicAsync(dtoList.SupplierId);
                dtoList.SupplierName = supplier.Name;

                return dtoList;
            }
            else
            {
                return null;
            }
        }

        private async Task<Product?> _getProductById(int id)
        {
            return await _productRepo.GetProductById(id);
        }

        public async Task<List<ProductShortDetaisDTO>?> GetAllProducts(QueryDTO queryDTO)
        {
            var prodDb = await _productRepo.GetAllProducts(queryDTO.pageIndex, queryDTO.pageSize, queryDTO.q);
            if (prodDb == null)
            {
                return null;
            }
            var supplierIds = prodDb.Select(p => p.SupplierId).Distinct();

            var suppliers = await _supplierClient.GetSuppliersByIdsBasicAsync(supplierIds);

            var dtoList = _mapper.Map<List<ProductShortDetaisDTO>>(prodDb);

            foreach (var dto in dtoList)
            {
                dto.SupplierName = suppliers.FirstOrDefault(s => s.Id == dto.SupplierId)?.Name;
            }

            return dtoList;
        }

        public async Task<List<ProductDetailsDTO>?> GetProductByName(string name)
        {
            name = name.Trim().ToLower();
            var prodDb = await _productRepo.GetProductByName(name);

            if (prodDb == null || prodDb.Count <= 0)
            {
                return null;
            }

            var supIds = prodDb.Select(p => p.SupplierId).Distinct();

            var suppliers = await _supplierClient.GetSuppliersByIdsBasicAsync(supIds);

            var dtoList = _mapper.Map<List<ProductDetailsDTO>>(prodDb);

            foreach (var dto in dtoList)
            {
                dto.SupplierName = suppliers.FirstOrDefault(s => s.Id == dto.SupplierId)?.Name;
            }
            return dtoList;
        }

        public async Task<List<ProductShortDetaisDTO>?> SearchProduct(SearchProductDTO searchProductDTO)
        {
            var prodDb = await _productRepo.SearchProduct(searchProductDTO.name, searchProductDTO.brand, searchProductDTO.model, searchProductDTO.others, searchProductDTO.pageIndex, searchProductDTO.pageSize);

            if (prodDb == null || prodDb.Count <= 0)
            {
                return null;
            }

            var supplierIds = prodDb.Select(p => p.SupplierId).Distinct();

            var suppliers = await _supplierClient.GetSuppliersByIdsBasicAsync(supplierIds);

            var dtoList = _mapper.Map<List<ProductShortDetaisDTO>>(prodDb);

            foreach (var dto in dtoList)
            {
                dto.SupplierName = suppliers.FirstOrDefault(s => s.Id == dto.SupplierId)?.Name;
            }

            return dtoList;
        }

        public async Task<List<ProductShortDetaisDTO>?> GetProductsByIds(List<int> ids)
        {
            var productList = await _productRepo.GetProductsByIds(ids);

            var supIds = productList.Select(p=>p.SupplierId).Distinct().ToList();
            
            var suppliers = await _supplierClient.GetSuppliersByIdsBasicAsync(supIds);

            var prodDto = _mapper.Map<List<ProductShortDetaisDTO>>(productList);

            foreach(var dto in prodDto)
            {
                dto.SupplierName = suppliers.FirstOrDefault(s => s.Id == dto.SupplierId)?.Name;
            }

            return prodDto;
        }
    }
}
