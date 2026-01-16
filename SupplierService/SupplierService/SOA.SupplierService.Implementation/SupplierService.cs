using Microsoft.EntityFrameworkCore;
using SOA.SupplierService.Contracts;
using SOA.SupplierService.Contracts.Models;
using SOA.SupplierService.Implementation.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SOA.SupplierService.Implementation
{
    public class SupplierService : ISupplierService
    {
        private readonly SupplierDbContext _context;

        public SupplierService(SupplierDbContext context)
        {
            _context = context;
        }

        public async Task<Supplier> GetSupplierByIdAsync(int id, int userId)
        {
            return await _context.Suppliers
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);
        }

        public async Task<IEnumerable<Supplier>> GetAllSuppliersAsync(int userId)
        {
            return await _context.Suppliers
                .Where(s => s.UserId == userId)
                .ToListAsync();
        }

        public async Task<Supplier> CreateSupplierAsync(Supplier newSupplier)
        {
            _context.Suppliers.Add(newSupplier);
            await _context.SaveChangesAsync();
            return newSupplier;
        }

        public async Task<bool> UpdateSupplierAsync(Supplier supplierToUpdate, int userId)
        {
            var existingSupplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.Id == supplierToUpdate.Id && s.UserId == userId);

            if (existingSupplier == null) return false;

            // Cập nhật các thuộc tính (Không còn MaterialType)
            existingSupplier.Name = supplierToUpdate.Name;
            existingSupplier.ContactPerson = supplierToUpdate.ContactPerson;
            existingSupplier.Phone = supplierToUpdate.Phone;
            existingSupplier.Address = supplierToUpdate.Address;

            _context.Suppliers.Update(existingSupplier);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteSupplierAsync(int id, int userId)
        {
            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

            if (supplier == null) return false;

            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}