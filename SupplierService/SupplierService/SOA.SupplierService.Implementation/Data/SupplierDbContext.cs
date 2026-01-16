using Microsoft.EntityFrameworkCore;
using SOA.SupplierService.Contracts.Models;

namespace SOA.SupplierService.Implementation.Data
{
    public class SupplierDbContext : DbContext
    {
        public SupplierDbContext(DbContextOptions<SupplierDbContext> options)
            : base(options) { }

        public DbSet<Supplier> Suppliers { get; set; }
    }
}