using System.Diagnostics;
using LumeraShop.Models;
using LumeraShop.Models.ViewModels;
using LumeraShop.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LumeraShop.Controllers;

public class HomeController : Controller
{
    private readonly IProductService _products;
    public HomeController(IProductService products) => _products = products;

    public async Task<IActionResult> Index()
    {
        // Лаб.2: передача рядка і числа з контролера у представлення.
        ViewBag.Slogan = "LUMERA — сяйво у кожній краплі";

        var vm = new HomeViewModel
        {
            PromoMessage = "Знижка тижня на догляд за обличчям!",
            DiscountPercent = 15,
            Featured = await _products.GetFeaturedAsync(3)
        };
        return View(vm);
    }

    public IActionResult About() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
