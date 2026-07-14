using LumeraShop.Models;

namespace LumeraShop.Services.Interfaces;

public interface IReviewService
{
    Task<IReadOnlyList<Review>> GetForProductAsync(int productId);
    Task AddAsync(Review review);
}
