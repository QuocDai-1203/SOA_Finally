using Microsoft.EntityFrameworkCore;
using ProductService.Contract.Models;
using System.Collections.Generic;

namespace ProductService.Implement.Data
{
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();
    }
}
