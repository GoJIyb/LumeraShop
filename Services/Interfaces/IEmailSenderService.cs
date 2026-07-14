namespace LumeraShop.Services.Interfaces;

// Лаб.7: відправлення листів (підтвердження пошти, скидання паролю).
public interface IEmailSenderService
{
    Task SendAsync(string toEmail, string subject, string htmlBody);
}
