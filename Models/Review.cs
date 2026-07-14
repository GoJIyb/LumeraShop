using System.ComponentModel.DataAnnotations;

namespace LumeraShop.Models;

// Лаб.4: таблиця №3. Зв'язок 1 -> багато з Product.
public class Review
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Автор")]
    [StringLength(80)]
    public string Author { get; set; } = string.Empty;

    [Display(Name = "Оцінка")]
    [Range(1, 5)]
    public int Rating { get; set; } = 5;

    [Display(Name = "Відгук")]
    [StringLength(500)]
    public string? Text { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int ProductId { get; set; }
    public Product? Product { get; set; }
}
