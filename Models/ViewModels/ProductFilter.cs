namespace LumeraShop.Models.ViewModels;

// Лаб.4: модель для фільтрації товарів на сторінці.
public class ProductFilter
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? Sort { get; set; } // name | price_asc | price_desc
}
