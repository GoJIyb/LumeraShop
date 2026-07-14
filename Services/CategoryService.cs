using LumeraShop.Data;
using LumeraShop.Models;
using LumeraShop.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LumeraShop.Services;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _db;
    public CategoryService(ApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyList<Category>> GetAllAsync() =>
        await _db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();

    public async Task<Category?> GetByIdAsync(int id) =>
        await _db.Categories.FindAsync(id);
}
