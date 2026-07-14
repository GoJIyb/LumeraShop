using LumeraShop.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LumeraShop.Data;

// Лаб.4: ініціалізація схеми БД та початкових даних.
// Лаб.6: створення ролей Admin/Customer та користувача-адміністратора.
public static class DbInitializer
{
    public const string AdminRole = "Admin";
    public const string CustomerRole = "Customer";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var ctx = services.GetRequiredService<ApplicationDbContext>();
        // Гарантуємо створення БД (для навчального запуску без EF-міграцій).
        await ctx.Database.EnsureCreatedAsync();

        var roleMgr = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userMgr = services.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in new[] { AdminRole, CustomerRole })
            if (!await roleMgr.RoleExistsAsync(role))
                await roleMgr.CreateAsync(new IdentityRole(role));

        // Адміністратор (підтверджений e-mail, щоб одразу можна було увійти).
        const string adminName = "admin";
        if (await userMgr.FindByNameAsync(adminName) is null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminName,
                Email = "admin@lumera.local",
                EmailConfirmed = true,
                FullName = "Адміністратор LUMERA"
            };
            await userMgr.CreateAsync(admin, "admin");   // спрощений пароль (Лаб.7)
            await userMgr.AddToRoleAsync(admin, AdminRole);
        }

        if (await ctx.Categories.AnyAsync()) return;   // дані вже є

        var face = new Category { Name = "Догляд за обличчям", Description = "Креми, сироватки, маски" };
        var lips = new Category { Name = "Декоративна косметика", Description = "Помади, тіні, туш" };
        var hair = new Category { Name = "Догляд за волоссям", Description = "Шампуні та маски" };
        ctx.Categories.AddRange(face, lips, hair);

        string Img(string t) => $"https://placehold.co/600x400/efd9d1/7a4a3a?text={Uri.EscapeDataString(t)}";

        ctx.Products.AddRange(
            new Product { Name = "Зволожуючий крем Aqua Glow", Category = face, Price = 459m, Stock = 24,
                Specification = "50 мл", ImageUrl = Img("Aqua Glow"),
                Description = "Легкий денний крем з гіалуроновою кислотою для глибокого зволоження." },
            new Product { Name = "Сироватка з вітаміном C", Category = face, Price = 689m, Stock = 15,
                Specification = "30 мл", ImageUrl = Img("Vitamin C"),
                Description = "Освітлююча сироватка, вирівнює тон та надає сяйва." },
            new Product { Name = "Матова помада Velvet Rose", Category = lips, Price = 329m, Stock = 40,
                Specification = "3.5 г", ImageUrl = Img("Velvet Rose"),
                Description = "Стійка матова помада з оксамитовою текстурою." },
            new Product { Name = "Палетка тіней Sunset", Category = lips, Price = 749m, Stock = 12,
                Specification = "12 кольорів", ImageUrl = Img("Sunset Palette"),
                Description = "Теплі відтінки для денного та вечірнього макіяжу." },
            new Product { Name = "Відновлюючий шампунь Keratin", Category = hair, Price = 289m, Stock = 30,
                Specification = "250 мл", ImageUrl = Img("Keratin"),
                Description = "Шампунь з кератином для пошкодженого волосся." },
            new Product { Name = "Поживна маска Argan", Category = hair, Price = 399m, Stock = 18,
                Specification = "200 мл", ImageUrl = Img("Argan Mask"),
                Description = "Інтенсивна маска з аргановою олією." }
        );
        await ctx.SaveChangesAsync();

        var firstProduct = await ctx.Products.FirstAsync();
        ctx.Reviews.AddRange(
            new Review { Product = firstProduct, Author = "Олена", Rating = 5, Text = "Шкіра стала набагато м'якшою!" },
            new Review { Product = firstProduct, Author = "Ірина", Rating = 4, Text = "Гарний крем, приємний аромат." }
        );
        await ctx.SaveChangesAsync();
    }
}
