using ECommerceApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;

namespace ECommerceApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);


        modelBuilder.Entity<User>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Product>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Order>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<OrderItem>().HasQueryFilter(e => !e.IsDeleted);


        modelBuilder.Entity<Order>()
            .HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Product)
            .WithMany()
            .HasForeignKey(oi => oi.ProductId);

        var fixedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);


        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Username = "admin", Email = "admin@example.com", PasswordHash = "admin123", Role = "Admin", CreatedAt = fixedDate },
            new User { Id = 2, Username = "user", Email = "user@example.com", PasswordHash = "user123", Role = "User", CreatedAt = fixedDate }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop", Price = 1500, Stock = 10, CreatedAt = fixedDate },
            new Product { Id = 2, Name = "Mouse", Price = 25, Stock = 50, CreatedAt = fixedDate }
        );
    }
}
