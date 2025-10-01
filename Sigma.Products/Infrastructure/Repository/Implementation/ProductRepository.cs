using Microsoft.EntityFrameworkCore;
using Sigma.Products.Application.DTOs;
using Sigma.Products.Infrastructure.Data.Models;
using Sigma.Products.Infrastructure.Data.SQL;
using Sigma.Products.Infrastructure.Repository.Interfaces;

namespace Sigma.Products.Infrastructure.Repository.Implementation
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _appDbContext;
        public ProductRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<int> Create(Product p)
        {
            _appDbContext.Add<Product>(p);
            return await _appDbContext.SaveChangesAsync();
        }

        public async Task<int> Update(Product p)
        {
            return await _appDbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(int id)
        {
            var productDb = await GetProductById(id);

            if (productDb == null)
            {
                return 0;
            }
            _appDbContext.Remove(productDb);
            return await _appDbContext.SaveChangesAsync();
        }

        public async Task<Product?> GetProductById(int id)
        {
            return await _appDbContext.Products.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Product>?> GetProductsByIds(List<int> ids)
        {
            return await _appDbContext.Products.Where(p => ids.Contains(p.Id)).ToListAsync();
        }

        public async Task<List<Product>> GetProductByName(string name)
        {
            var query = _appDbContext.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(p =>
                 EF.Functions.Like(p.Name, $"%{name}%") ||
                  EF.Functions.Like(p.Brand, $"%{name}%") ||
                 EF.Functions.Like(p.Description, $"%{name}%"));

                return await query.ToListAsync();
            }

            return await query.ToListAsync(); // returns empty list if no matches
        }

        public async Task<List<Product>> GetAllProducts(int pageIndex, int pageSize, string q)
        {
            var query = _appDbContext.Products.AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(p =>
                EF.Functions.Like(p.Name, $"% {q} %") ||
                EF.Functions.Like(p.Brand, $"% {q}%") ||
                EF.Functions.Like(p.Model, $"% {q}%") ||
                EF.Functions.Like(p.Description, $"% {q}%") ||
                EF.Functions.Like(p.Specifications, $"% {q}%"));
            }
            return await query.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<List<Product>?> SearchProduct(string name, string brand, string model, string others, int pageIndex, int pageSize)
        {
            var query = _appDbContext.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(p => p.Name.Contains(name));
            }
            if (!string.IsNullOrWhiteSpace(brand))
            {
                query = query.Where(p => p.Brand.Contains(brand));
            }
            if (!string.IsNullOrWhiteSpace(model))
            {
                query = query.Where(p => p.Model.Contains(model));
            }
            if (!string.IsNullOrWhiteSpace(others))
            {
                query = query.Where(p => p.Description.Contains(others) || p.Specifications.Contains(others));
            }

            return await query.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync();
        }
    }
}
