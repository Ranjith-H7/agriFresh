using Microsoft.EntityFrameworkCore;
using BillingApp.Models;
using System.IO;
using System;

namespace BillingApp.Data
{
    public class BillingDbContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "BillingApp",
                "billing.db"
            );

            // Ensure directory exists
            var dbDirectory = Path.GetDirectoryName(dbPath);
            if (!string.IsNullOrEmpty(dbDirectory) && !Directory.Exists(dbDirectory))
            {
                Directory.CreateDirectory(dbDirectory);
            }

            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Order)
                .WithMany(o => o.OrderDetails)
                .HasForeignKey(od => od.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Product)
                .WithMany(p => p.OrderDetails)
                .HasForeignKey(od => od.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed initial products - 10 items
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Mushroom", Unit = "kg", Price = 150.00m, StockQuantity = 100, LowStockAlert = 10 },
                new Product { Id = 2, Name = "Paneer", Unit = "kg", Price = 300.00m, StockQuantity = 50, LowStockAlert = 10 },
                new Product { Id = 3, Name = "Baby Corn", Unit = "packet", Price = 80.00m, StockQuantity = 75, LowStockAlert = 15 },
                new Product { Id = 4, Name = "Candy", Unit = "packet", Price = 20.00m, StockQuantity = 200, LowStockAlert = 20 },
                new Product { Id = 5, Name = "Tomato Sauce", Unit = "bottle", Price = 45.00m, StockQuantity = 80, LowStockAlert = 10 },
                new Product { Id = 6, Name = "Cheese", Unit = "kg", Price = 450.00m, StockQuantity = 30, LowStockAlert = 5 },
                new Product { Id = 7, Name = "Butter", Unit = "packet", Price = 55.00m, StockQuantity = 60, LowStockAlert = 10 },
                new Product { Id = 8, Name = "Nandi Milk", Unit = "litre", Price = 65.00m, StockQuantity = 100, LowStockAlert = 20 },
                new Product { Id = 9, Name = "Curd", Unit = "kg", Price = 50.00m, StockQuantity = 40, LowStockAlert = 10 },
                new Product { Id = 10, Name = "Ghee", Unit = "kg", Price = 550.00m, StockQuantity = 25, LowStockAlert = 5 }
            );

            // Seed default customers - 5 customers
            modelBuilder.Entity<Customer>().HasData(
                new Customer { Id = 1, Name = "Antodary Store", Phone = "9876543210", Address = "123 Main Street", Location = "Chennai", CreatedDate = DateTime.Now },
                new Customer { Id = 2, Name = "Krishna Traders", Phone = "9876543211", Address = "45 Market Road", Location = "Bangalore", CreatedDate = DateTime.Now },
                new Customer { Id = 3, Name = "Lakshmi Enterprises", Phone = "9876543212", Address = "78 Temple Street", Location = "Coimbatore", CreatedDate = DateTime.Now },
                new Customer { Id = 4, Name = "Ganesh Retail", Phone = "9876543213", Address = "12 Shopping Complex", Location = "Madurai", CreatedDate = DateTime.Now },
                new Customer { Id = 5, Name = "Murugan Stores", Phone = "9876543214", Address = "56 Bus Stand Road", Location = "Trichy", CreatedDate = DateTime.Now }
            );
        }
    }
}
