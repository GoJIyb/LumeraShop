using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LumeraShop.Models;

// Лаб.1/2/4: основна модель-сутність косметичного товару (Варіант 8).
public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву товару")]
    [Display(Name = "Назва")]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Опис / характеристики")]
    [StringLength(1000)]
    public string? Description { get; set; }

    [Display(Name = "Об'єм / характеристика")]
    [StringLength(60)]
    public string? Specification { get; set; }

    [Display(Name = "Ціна, ₴")]
    [Range(0, 1_000_000, ErrorMessage = "Ціна має бути додатною")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    [Display(Name = "Посилання на фото")]
    [StringLength(400)]
    public string? ImageUrl { get; set; }

    [Display(Name = "Кількість на складі")]
    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    // Зовнішній ключ -> Category (Лаб.4)
    [Display(Name = "Категорія")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
