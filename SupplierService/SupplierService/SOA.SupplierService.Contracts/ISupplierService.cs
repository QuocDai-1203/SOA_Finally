using System.Collections.Generic;
using System.Threading.Tasks;
using SOA.SupplierService.Contracts.Models;

namespace SOA.SupplierService.Contracts
{
    public interface ISupplierService
    {
        Task<Supplier> GetSupplierByIdAsync(int id, int userId);
        Task<IEnumerable<Supplier>> GetAllSuppliersAsync(int userId);
        Task<Supplier> CreateSupplierAsync(Supplier supplier);
        Task<bool> UpdateSupplierAsync(Supplier supplier, int userId);
        Task<bool> DeleteSupplierAsync(int id, int userId);
    }
}