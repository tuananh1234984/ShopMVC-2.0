namespace Web_Store.Models;

using Web_Store.Data.Models;

public class ProductDetailViewModel
{
    public Product Product { get; set; } = null!;
    public List<Product> Others { get; set; } = new();
}
