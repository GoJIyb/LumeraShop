using LumeraShop.Models;

namespace LumeraShop.Models.ViewModels;

public class ProductListViewModel
{
    public IReadOnlyList<Product> Products { get; set; } = new List<Product>();
    public IReadOnlyList<Category> Categories { get; set; } = new List<Category>();
    public ProductFilter Filter { get; set; } = new();
}
