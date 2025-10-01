using Sigma.Suppliers.Application.DTOs;
using Sigma.Suppliers.Infrastructure.Data.Models;

namespace Sigma.Suppliers.Infrastructure.Repository.Interfaces
{
    public interface ISupplierRepository
    {
        Task<int> Create(Supplier s);
        Task<int> Update(Supplier s);
        Task<int> Delete(int id);
        Task<List<Supplier>> GetAllSuppliersBasic();
        Task<List<Supplier>> GetAllSuppliers();
        Task<Supplier?> GetSupplierById(int id);
        Task<List<Supplier>> GetSuppliersByIdsAsync(IEnumerable<int> ids);
        Task<List<Supplier>> GetSuppliersByIdsBasicAsync(IEnumerable<int> ids);
    }
}
