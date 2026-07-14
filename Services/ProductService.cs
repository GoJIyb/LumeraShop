using LumeraShop.Data;
using LumeraShop.Models;
using LumeraShop.Models.ViewModels;
using LumeraShop.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LumeraShop.Services;

// Лаб.5: реалізація бізнес-логіки роботи з товарами (вилучена з контролера).
// Лаб.6: усі методи асинхронні (async/await).
public class ProductService : IProductService
{
    private readonly ApplicationDbContext _db;
    public ProductService(ApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyList<Product>> GetFilteredAsync(ProductFilter f)
    {
        IQueryable<Product> q = _db.Products.Include(p => p.Category);

        // Лаб.4: фільтрація даних
        if (!string.IsNullOrWhiteSpace(f.Search))
            q = q.Where(p => p.Name.Contains(f.Search) ||
                             (p.Description != null && p.Description.Contains(f.Search)));
        if (f.CategoryId is > 0)
            q = q.Where(p => p.CategoryId == f.CategoryId);
        if (f.MinPrice is not null)
            q = q.Where(p => p.Price >= f.MinPrice);
        if (f.MaxPrice is not null)
            q = q.Where(p => p.Price <= f.MaxPrice);

        q = f.Sort switch
        {
            "price_asc" => q.OrderBy(p => p.Price),
            "price_desc" => q.OrderByDescending(p => p.Price),
            _ => q.OrderBy(p => p.Name)
        };

        return await q.AsNoTracking().ToListAsync();
    }

    public async Task<IReadOnlyList<Product>> GetFeaturedAsync(int count) =>
        await _db.Products.Include(p => p.Category)
            .OrderByDescending(p => p.Id).Take(count).AsNoTracking().ToListAsync();

    public async Task<Product?> GetByIdAsync(int id) =>
        await _db.Products.Include(p => p.Category)
            .Include(p => p.Reviews)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task CreateAsync(Product product)
    {
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        _db.Products.Update(product);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var p = await _db.Products.FindAsync(id);
        if (p is not null)
        {
            _db.Products.Remove(p);
            await _db.SaveChangesAsync();
        }
    }

    public Task<bool> ExistsAsync(int id) => _db.Products.AnyAsync(p => p.Id == id);
}
