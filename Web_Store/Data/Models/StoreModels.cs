using System.ComponentModel.DataAnnotations;

namespace Web_Store.Data.Models;

public class Category
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public ICollection<Product>? Products { get; set; }
}

public class Product
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }

    public decimal? Price { get; set; }
    public string? ImageUrl { get; set; }

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
    public ICollection<OrderProduct>? OrderProducts { get; set; }
}

public class Order
{
    public int Id { get; set; }
    [StringLength(450)]
    public string UserId { get; set; } = null!;
    public string? Status { get; set; }
    public DateTime? CreatedAt { get; set; }

    public ICollection<OrderProduct>? OrderProducts { get; set; }
}

public class OrderProduct
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public int? Quantity { get; set; }
    public double? Price { get; set; }
}
