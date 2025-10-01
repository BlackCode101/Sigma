using Sigma.Products.Application.DTOs;
using Sigma.Products.Infrastructure.Data.Models;

namespace Sigma.Products.Infrastructure.Repository.Interfaces
{
    public interface IProductRepository
    {
        Task<int> Create(Product p);
        Task<int> Update(Product p);
        Task<int> Delete(int id);
        Task<Product?> GetProductById(int id);
        Task<List<Product>> GetProductByName(string name);
        Task<List<Product>> GetAllProducts(int pageIndex, int pageSize, string q);
        Task<List<Product>?> SearchProduct(string name, string brand, string model, string others, int pageIndex, int pageSize);
        Task<List<Product>?> GetProductsByIds(List<int> ids);
    }
}
