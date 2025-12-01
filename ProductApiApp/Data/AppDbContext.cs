using Microsoft.EntityFrameworkCore;
using ProductApiApp.Entities;

namespace ProductApiApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<Product> Products => Set<Product>();

        
        public DbSet<AppUser> Users => Set<AppUser>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Sample Chair", Category = "Furniture", Price = 49.99m, StockQuantity = 10, CreatedAt = System.DateTime.UtcNow },
                new Product { Id = 2, Name = "USB-C Cable", Category = "Electronics", Price = 9.99m, StockQuantity = 0, CreatedAt = System.DateTime.UtcNow }
            );
        }
    }
}
