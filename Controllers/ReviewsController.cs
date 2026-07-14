using LumeraShop.Models;
using LumeraShop.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LumeraShop.Controllers;

// Лаб.6: додавати відгук може лише авторизований користувач (будь-яка роль).
public class ReviewsController : Controller
{
    private readonly IReviewService _reviews;
    public ReviewsController(IReviewService reviews) => _reviews = reviews;

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int rating, string? text)
    {
        await _reviews.AddAsync(new Review
        {
            ProductId = productId,
            Author = User.Identity?.Name ?? "Гість",
            Rating = Math.Clamp(rating, 1, 5),
            Text = text
        });
        return RedirectToAction("Details", "Products", new { id = productId });
    }
}
