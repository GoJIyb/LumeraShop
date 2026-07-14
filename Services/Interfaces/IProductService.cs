using LumeraShop.Models;
using LumeraShop.Models.ViewModels;

namespace LumeraShop.Services.Interfaces;

// Лаб.5: контракт сервісу. Лаб.6: всі методи асинхронні.
public interface IProductService
{
    Task<IReadOnlyList<Product>> GetFilteredAsync(ProductFilter filter);
    Task<IReadOnlyList<Product>> GetFeaturedAsync(int count);
    Task<Product?> GetByIdAsync(int id);
    Task CreateAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
