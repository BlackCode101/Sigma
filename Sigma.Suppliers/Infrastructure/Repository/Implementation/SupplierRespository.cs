using Microsoft.EntityFrameworkCore;
using Sigma.Suppliers.Application.DTOs;
using Sigma.Suppliers.Infrastructure.Data.Models;
using Sigma.Suppliers.Infrastructure.Data.SQL;
using Sigma.Suppliers.Infrastructure.Repository.Interfaces;

namespace Sigma.Suppliers.Infrastructure.Repository.Implementation
{
    public class SupplierRespository : ISupplierRepository
    {
        private readonly AppDbContext _appDbContext;

        public SupplierRespository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<int> Create(Supplier s)
        {
            _appDbContext.Add(s);
            return await _appDbContext.SaveChangesAsync();
        }

        public async Task<int> Update(Supplier s)
        {
            return await _appDbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(int id)
        {
            var supDb = await GetSupplierById(id);

            if (supDb != null)
            {
                _appDbContext.Remove(supDb);
                return await _appDbContext.SaveChangesAsync();
            }
            else
            {
                return 0;
            }
        }

        public async Task<List<Supplier>> GetAllSuppliers()
        {
            return await _appDbContext.Suppliers.ToListAsync();
        }

        public async Task<List<Supplier>> GetAllSuppliersBasic()
        {
            return await _appDbContext.Suppliers.Select(s => new Supplier
            {
                Id = s.Id,
                Name = s.Name
            }).ToListAsync();
        }

        public async Task<Supplier?> GetSupplierById(int id)
        {
            return await _appDbContext.Suppliers.FindAsync(id);
        }

        public async Task<List<Supplier>> GetSuppliersByIdsBasicAsync(IEnumerable<int> ids)
        {
            return await _appDbContext.Suppliers
                .Where(s => ids.Contains(s.Id)).Select(s => new Supplier
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToListAsync();
        }

        public async Task<List<Supplier>> GetSuppliersByIdsAsync(IEnumerable<int> ids)
        {
            return await _appDbContext.Suppliers.Where(s => ids.Contains(s.Id)).ToListAsync();
        }
    }
}
