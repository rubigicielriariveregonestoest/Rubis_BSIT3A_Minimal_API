using Microsoft.EntityFrameworkCore;
using Rubis_BSIT3A_Minimal_API.Models;

namespace Rubis_BSIT3A_Minimal_API.Data
{
    public class ApplcationDBContext : DbContext
    {
        public ApplcationDBContext(DbContextOptions<ApplcationDBContext> options) : base(options) { }

        // DbSets represent the tables in your SQL Server database
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Customer> Customers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Defining the relationships using Fluent API for strict enforcement

            // One Category to Many Products
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId);

            // One Supplier to Many Products
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Supplier)
                .WithMany(s => s.Products)
                .HasForeignKey(p => p.SupplierId);
        }
    }
}