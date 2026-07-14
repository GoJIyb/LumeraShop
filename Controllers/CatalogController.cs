using LumeraShop.Models.ViewModels;
using LumeraShop.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LumeraShop.Controllers;

// Лаб.2: новий пункт меню "Каталог" з власним контролером і представленням.
// Лаб.4: фільтрація даних. Лаб.6: асинхронні дії.
public class CatalogController : Controller
{
    private readonly IProductService _products;
    private readonly ICategoryService _categories;

    public CatalogController(IProductService products, ICategoryService categories)
    {
        _products = products;
        _categories = categories;
    }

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
}
