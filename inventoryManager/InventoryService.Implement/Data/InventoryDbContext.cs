using InventoryService.Contract.Models;
using Microsoft.EntityFrameworkCore;
// using System.Collections.Generic; // Không cần thiết nếu không dùng List ở đây

namespace InventoryService.Implement.Data
{
    public class InventoryDbContext : DbContext
    {
        public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options) { }

        // SỬA: Đổi tên Products -> InventoryItems
        public DbSet<InventoryItem> InventoryItems { get; set; } = null!;
    }
}