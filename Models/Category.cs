using System.ComponentModel.DataAnnotations;

namespace LumeraShop.Models;

// Лаб.4: таблиця №1. Зв'язок 1 -> багато з Product.
public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву категорії")]
    [Display(Name = "Категорія")]
    [StringLength(60)]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Опис")]
    [StringLength(300)]
    public string? Description { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
