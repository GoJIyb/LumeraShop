using LumeraShop.Data;
using LumeraShop.Models;
using LumeraShop.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LumeraShop.Services;

public class ReviewService : IReviewService
{
    private readonly ApplicationDbContext _db;
    public ReviewService(ApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyList<Review>> GetForProductAsync(int productId) =>
        await _db.Reviews.Where(r => r.ProductId == productId)
            .OrderByDescending(r => r.CreatedAt).AsNoTracking().ToListAsync();

    public async Task AddAsync(Review review)
    {
        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();
    }
}
