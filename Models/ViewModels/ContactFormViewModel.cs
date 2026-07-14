using System.ComponentModel.DataAnnotations;

namespace LumeraShop.Models.ViewModels;

// Лаб.2: модель, що передається З представлення НА контролер (HTTP POST).
public class ContactFormViewModel
{
    [Required(ErrorMessage = "Введіть ім'я")]
    [Display(Name = "Ваше ім'я")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть e-mail")]
    [EmailAddress(ErrorMessage = "Некоректний e-mail")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть повідомлення")]
    [Display(Name = "Повідомлення")]
    [StringLength(800)]
    public string Message { get; set; } = string.Empty;

    public bool Sent { get; set; }
}
