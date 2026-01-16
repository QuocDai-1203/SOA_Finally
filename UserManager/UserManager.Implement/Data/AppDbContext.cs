using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using UserManager.Contract.Models;

namespace UserManager.Implement.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } = null!;
    }
}