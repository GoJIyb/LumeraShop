using LumeraShop.Models;
using LumeraShop.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LumeraShop.Controllers;

// Лаб.7: scaffolded items керування акаунтом.
[Authorize]
public class ManageController : Controller
{
    private readonly UserManager<ApplicationUser> _userMgr;
    private readonly SignInManager<ApplicationUser> _signInMgr;

    public ManageController(UserManager<ApplicationUser> userMgr, SignInManager<ApplicationUser> signInMgr)
    {
        _userMgr = userMgr;
        _signInMgr = signInMgr;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _userMgr.GetUserAsync(User);
        return View(user);
    }

    [HttpGet] public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await _userMgr.GetUserAsync(User);
        var result = await _userMgr.ChangePasswordAsync(user!, model.OldPassword, model.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
            return View(model);
        }
        await _signInMgr.RefreshSignInAsync(user!);
        TempData["Msg"] = "Пароль змінено.";
        return RedirectToAction(nameof(Index));
    }
}
