using LumeraShop.Data;
using LumeraShop.Models;
using LumeraShop.Models.ViewModels;
using LumeraShop.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LumeraShop.Controllers;

// Лаб.4: повний набір CRUD-операцій над товарами.
// Лаб.5: уся логіка даних винесена в IProductService.
// Лаб.6: дії асинхронні; адмінська частина доступна лише ролі Admin.
public class ProductsController : Controller
{
    private readonly IProductService _products;
    private readonly ICategoryService _categories;

    public ProductsController(IProductService products, ICategoryService categories)
    {
        _products = products;
        _categories = categories;
    }

    // READ (список) — доступний усім, з фільтрацією
    public async Task<IActionResult> Index([FromQuery] ProductFilter filter)
    {
        var vm = new ProductListViewModel
        {
            Products = await _products.GetFilteredAsync(filter),
            Categories = await _categories.GetAllAsync(),
            Filter = filter
        };
        return View(vm);
    }

    // READ (деталі)
    public async Task<IActionResult> Details(int id)
    {
        var product = await _products.GetByIdAsync(id);
        return product is null ? NotFound() : View(product);
    }

    // CREATE
    [Authorize(Roles = DbInitializer.AdminRole)]
    public async Task<IActionResult> Create()
    {
        await PopulateCategoriesAsync();
        return View(new Product());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = DbInitializer.AdminRole)]
    public async Task<IActionResult> Create(Product product)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(product.CategoryId);
            return View(product);
        }
        await _products.CreateAsync(product);
        TempData["Msg"] = "Товар додано.";
        return RedirectToAction(nameof(Index));
    }

    // UPDATE
    [Authorize(Roles = DbInitializer.AdminRole)]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _products.GetByIdAsync(id);
        if (product is null) return NotFound();
        await PopulateCategoriesAsync(product.CategoryId);
        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = DbInitializer.AdminRole)]
    public async Task<IActionResult> Edit(int id, Product product)
    {
        if (id != product.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(product.CategoryId);
            return View(product);
        }
        await _products.UpdateAsync(product);
        TempData["Msg"] = "Товар оновлено.";
        return RedirectToAction(nameof(Index));
    }

    // DELETE
    [Authorize(Roles = DbInitializer.AdminRole)]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _products.GetByIdAsync(id);
        return product is null ? NotFound() : View(product);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = DbInitializer.AdminRole)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _products.DeleteAsync(id);
        TempData["Msg"] = "Товар видалено.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateCategoriesAsync(int? selected = null)
    {
        var cats = await _categories.GetAllAsync();
        ViewBag.Categories = new SelectList(cats, "Id", "Name", selected);
    }
}
