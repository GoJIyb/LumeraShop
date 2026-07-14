using System.Text;
using LumeraShop.Data;
using LumeraShop.Models;
using LumeraShop.Models.ViewModels;
using LumeraShop.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace LumeraShop.Controllers;

// Лаб.7: власні (scaffolded) сторінки Identity.
//  - вхід за нікнеймом (UserName), а не за e-mail;
//  - реальне підтвердження пошти посиланням;
//  - відновлення паролю поштою.
public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userMgr;
    private readonly SignInManager<ApplicationUser> _signInMgr;
    private readonly IEmailSenderService _email;

    public AccountController(UserManager<ApplicationUser> userMgr,
        SignInManager<ApplicationUser> signInMgr, IEmailSenderService email)
    {
        _userMgr = userMgr;
        _signInMgr = signInMgr;
        _email = email;
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = new ApplicationUser
        {
            UserName = model.UserName,
            Email = model.Email,
            FullName = model.FullName
        };
        var result = await _userMgr.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
            return View(model);
        }

        // Усі нові користувачі — у роль Customer (Лаб.6)
        await _userMgr.AddToRoleAsync(user, DbInitializer.CustomerRole);

        // Лаб.7: формуємо реальне посилання для підтвердження пошти
        var token = await _userMgr.GenerateEmailConfirmationTokenAsync(user);
        token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
        var link = Url.Action(nameof(ConfirmEmail), "Account",
            new { userId = user.Id, token }, Request.Scheme)!;

        await _email.SendAsync(model.Email, "Підтвердження реєстрації в LUMERA",
            $"<p>Вітаємо, {model.UserName}!</p>" +
            $"<p>Натисніть для підтвердження пошти: <a href='{link}'>підтвердити</a></p>");

        return RedirectToAction(nameof(RegisterConfirmation));
    }

    [HttpGet]
    public IActionResult RegisterConfirmation() => View();

    [HttpGet]
    public async Task<IActionResult> ConfirmEmail(string userId, string token)
    {
        var user = await _userMgr.FindByIdAsync(userId);
        if (user is null) return View("ConfirmEmail", false);

        var decoded = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
        var result = await _userMgr.ConfirmEmailAsync(user, decoded);
        return View("ConfirmEmail", result.Succeeded);
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(model);

        // Лаб.7: вхід саме за нікнеймом
        var result = await _signInMgr.PasswordSignInAsync(
            model.UserName, model.Password, model.RememberMe, lockoutOnFailure: false);

        if (result.Succeeded)
            return LocalRedirect(returnUrl ?? Url.Action("Index", "Home")!);

        if (result.IsNotAllowed)
            ModelState.AddModelError("", "Спочатку підтвердіть e-mail (посилання у листі / у логах App_Data/emails).");
        else
            ModelState.AddModelError("", "Невірний нікнейм або пароль.");
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInMgr.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet] public IActionResult ForgotPassword() => View(new ForgotPasswordViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await _userMgr.FindByEmailAsync(model.Email);
        if (user is not null)
        {
            var token = await _userMgr.GeneratePasswordResetTokenAsync(user);
            token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var link = Url.Action(nameof(ResetPassword), "Account",
                new { email = model.Email, token }, Request.Scheme)!;
            await _email.SendAsync(model.Email, "Відновлення паролю LUMERA",
                $"<p>Для зміни паролю перейдіть: <a href='{link}'>скинути пароль</a></p>");
        }
        return RedirectToAction(nameof(ForgotPasswordConfirmation));
    }

    [HttpGet] public IActionResult ForgotPasswordConfirmation() => View();

    [HttpGet]
    public IActionResult ResetPassword(string email, string token) =>
        View(new ResetPasswordViewModel { Email = email, Token = token });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await _userMgr.FindByEmailAsync(model.Email);
        if (user is not null)
        {
            var decoded = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(model.Token));
            var result = await _userMgr.ResetPasswordAsync(user, decoded, model.Password);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
                return View(model);
            }
        }
        return RedirectToAction(nameof(ResetPasswordConfirmation));
    }

    [HttpGet] public IActionResult ResetPasswordConfirmation() => View();

    [HttpGet] public IActionResult AccessDenied() => View();
}
