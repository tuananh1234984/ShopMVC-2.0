using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Web_Store.Data.Models;

namespace Web_Store.Data;

public class AppDBContext : IdentityDbContext<AppUser, IdentityRole, string>
{
    public AppDBContext(DbContextOptions<AppDBContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);

        // Seed Categories
        builder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Category A", Description = "General products A" },
            new Category { Id = 2, Name = "Category B", Description = "General products B" },
            new Category { Id = 3, Name = "Category C", Description = "General products C" }
        );

        // Seed Products with local image paths to keep the original UI images
        builder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Ut eu feugiat", Description = "Product 01", Price = 100m, ImageUrl = "/asset/images/product/01.jpg", CategoryId = 1 },
            new Product { Id = 2, Name = "Curabitur et turpis", Description = "Product 02", Price = 200m, ImageUrl = "/asset/images/product/02.jpg", CategoryId = 1 },
            new Product { Id = 3, Name = "Mauris consectetur", Description = "Product 03", Price = 120m, ImageUrl = "/asset/images/product/03.jpg", CategoryId = 1 },
            new Product { Id = 4, Name = "Proin volutpat", Description = "Product 04", Price = 260m, ImageUrl = "/asset/images/product/04.jpg", CategoryId = 2 },
            new Product { Id = 5, Name = "Aenean tempus", Description = "Product 05", Price = 80m, ImageUrl = "/asset/images/product/05.jpg", CategoryId = 2 },
            new Product { Id = 6, Name = "Nulla luctus urna", Description = "Product 06", Price = 193m, ImageUrl = "/asset/images/product/06.jpg", CategoryId = 2 },
            new Product { Id = 7, Name = "Pellentesque egestas", Description = "Product 07", Price = 30m, ImageUrl = "/asset/images/product/07.jpg", CategoryId = 3 },
            new Product { Id = 8, Name = "Suspendisse porttitor", Description = "Product 08", Price = 220m, ImageUrl = "/asset/images/product/08.jpg", CategoryId = 3 },
            new Product { Id = 9, Name = "Nam vehicula", Description = "Product 09", Price = 65m, ImageUrl = "/asset/images/product/09.jpg", CategoryId = 3 }
        );
    }

    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<Order> Orders { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<OrderProduct> OrderProducts { get; set; } = null!;
}
