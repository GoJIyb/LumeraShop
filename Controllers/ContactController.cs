using LumeraShop.Models.ViewModels;
using LumeraShop.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LumeraShop.Controllers;

// Лаб.2: передача моделі З представлення НА контролер (HTTP POST + ModelState).
public class ContactController : Controller
{
    private readonly IEmailSenderService _email;
    public ContactController(IEmailSenderService email) => _email = email;

    [HttpGet]
    public IActionResult Index() => View(new ContactFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ContactFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _email.SendAsync("manager@lumera.local",
            $"Звернення від {model.Name}",
            $"<p>{model.Message}</p><p>Контакт: {model.Email}</p>");

        model.Sent = true;
        ModelState.Clear();
        return View(new ContactFormViewModel { Sent = true });
    }
}
