using LumeraShop.Models;

namespace LumeraShop.Models.ViewModels;

public class HomeViewModel
{
    // Лаб.2: число/рядок, що передається з контролера у представлення.
    public string PromoMessage { get; set; } = string.Empty;
    public int DiscountPercent { get; set; }
    public IReadOnlyList<Product> Featured { get; set; } = new List<Product>();
}
