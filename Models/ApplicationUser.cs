using Microsoft.AspNetCore.Identity;

namespace LumeraShop.Models;

// Лаб.7: розширюємо стандартного IdentityUser додатковим полем.
// Вхід здійснюється за нікнеймом (UserName), а не за e-mail.
public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
}
