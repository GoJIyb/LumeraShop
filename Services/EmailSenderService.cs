using System.Net;
using System.Net.Mail;
using LumeraShop.Services.Interfaces;

namespace LumeraShop.Services;

// Лаб.7: реальне відправлення листів через SMTP (підтвердження пошти, скидання паролю).
// Якщо SMTP вимкнено (EmailSettings:Enabled = false) або станеться помилка надсилання —
// лист зберігається у файл App_Data/emails/*.html і виводиться в консоль,
// тож посилання для підтвердження завжди залишається доступним.
public class EmailSenderService : IEmailSenderService
{
    private readonly IConfiguration _cfg;
    private readonly ILogger<EmailSenderService> _log;
    private readonly IWebHostEnvironment _env;

    public EmailSenderService(IConfiguration cfg, ILogger<EmailSenderService> log, IWebHostEnvironment env)
    {
        _cfg = cfg; _log = log; _env = env;
    }

    public async Task SendAsync(string toEmail, string subject, string htmlBody)
    {
        var s = _cfg.GetSection("EmailSettings");
        bool enabled = s.GetValue<bool>("Enabled");
        var user = s["SmtpUser"];
        var pass = s["SmtpPass"];

        if (enabled && !string.IsNullOrWhiteSpace(user))
        {
            try
            {
                // Адреса відправника має збігатися з обліковим записом SMTP (вимога Gmail).
                var fromAddress = string.IsNullOrWhiteSpace(s["From"]) ? user! : s["From"]!;

                using var msg = new MailMessage
                {
                    From = new MailAddress(fromAddress, s["SenderName"] ?? "LUMERA"),
                    Subject = subject,
                    Body = htmlBody,
                    IsBodyHtml = true
                };
                msg.To.Add(toEmail);

                using var client = new SmtpClient(s["SmtpHost"], s.GetValue<int>("SmtpPort"))
                {
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    EnableSsl = s.GetValue<bool>("UseSsl"),          // STARTTLS для порту 587
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(user, pass)
                };

                await client.SendMailAsync(msg);
                _log.LogInformation("E-mail успішно надіслано на {Email}", toEmail);
                return;
            }
            catch (Exception ex)
            {
                // Не валимо реєстрацію через збій пошти — логуємо і зберігаємо лист у файл.
                _log.LogError(ex, "Помилка надсилання e-mail на {Email}. Лист збережено локально.", toEmail);
            }
        }

        // Резервний (DEV) режим: зберігаємо лист у файл та лог.
        var dir = Path.Combine(_env.ContentRootPath, "App_Data", "emails");
        Directory.CreateDirectory(dir);
        var file = Path.Combine(dir, $"{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}.html");
        await File.WriteAllTextAsync(file, $"<h3>To: {toEmail}</h3><h4>{subject}</h4>{htmlBody}");
        _log.LogWarning("DEV-EMAIL -> {Email}: {Subject} (файл: {File})", toEmail, subject, file);
    }
}
