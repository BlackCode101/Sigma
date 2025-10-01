using Sigma.Contracts;
using Sigma.Products.Application.DTOs;
using Sigma.Products.Infrastructure.Data.Models;

namespace Sigma.Products.Infrastructure.Services.Interfaces
{
    public interface IProductService
    {
        Task<int> Create(AddProductDTO p);
        Task<int> Update(UpdateProductDTO p);
        Task<int> Delete(int id);
        Task<ProductDetailsDTO?> GetProductById(int id);
        Task<List<ProductDetailsDTO>?> GetProductByName(string name);
        Task<List<ProductShortDetaisDTO>?> GetAllProducts(QueryDTO queryDTO);
        Task<List<ProductShortDetaisDTO>?> SearchProduct(SearchProductDTO searchProductDTO);
        Task<List<ProductShortDetaisDTO>?> GetProductsByIds(List<int> ids);
    }
}
