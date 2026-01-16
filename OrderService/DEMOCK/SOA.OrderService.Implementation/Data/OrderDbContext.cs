using Microsoft.EntityFrameworkCore;
using SOA.OrderService.Contracts.Models;

namespace SOA.OrderService.Implementation.Data
{
    public class OrderDbContext : DbContext
    {
        public OrderDbContext(DbContextOptions<OrderDbContext> options)
            : base(options) { }

        public DbSet<Order> Orders { get; set; }
    }
}