# LUMÉRA Cosmetics — навчальний проєкт ASP.NET Core MVC

Кумулятивний проєкт до лабораторних робіт №1–7.
**Студент:** Якубович Петро Сергійович, група **ІТБ-51м**, **Варіант 8** (косметична компанія).

Кожна лабораторна доповнює один і той самий сайт, тому всі 7 робіт зібрані в одному
застосунку (як і вимагає методичка: «Доповнити проєкт, розроблений у лабораторній №1…»).

---

## Як запустити

1. Встановіть **.NET SDK 8.0** — https://dotnet.microsoft.com/download
2. У теці проєкту виконайте:
   ```bash
   dotnet restore
   dotnet run
   ```
3. Відкрийте у браузері адресу, яку виведе консоль
   (зазвичай `https://localhost:7080` або `http://localhost:5080`).

База даних **SQLite** (`lumera.db`) та початкові дані створюються автоматично під час
першого запуску. Окрема установка SQL Server не потрібна.

### Тестовий обліковий запис адміністратора
| Нікнейм | Пароль |
|---------|--------|
| `admin` | `admin` |

Адміністратор бачить кнопки **Додати / Редагувати / Видалити** товар (CRUD).

---

## Підтвердження пошти / скидання паролю (Лаб.7)

За замовчуванням SMTP вимкнено (`appsettings.json → EmailSettings:Enabled = false`),
тому листи **зберігаються у файл** `App_Data/emails/*.html` і дублюються в консоль —
там і буде посилання для підтвердження пошти.

Щоб увімкнути **реальне** надсилання, заповніть у `appsettings.json`:
```json
"EmailSettings": {
  "Enabled": true,
  "SmtpHost": "smtp.gmail.com",
  "SmtpPort": 587,
  "UseSsl": true,
  "UserName": "ваша_пошта@gmail.com",
  "Password": "app-password"
}
```

---

## Як технічно реалізовано вимоги лабораторних

| Лаб | Що реалізовано | Де у коді |
|-----|----------------|-----------|
| №1 | Проєкт MVC + Identity, тема косметичної компанії (header/footer/content), Bootstrap-картка/кнопка/поле, таблиця цін | `Views/Shared/_Layout.cshtml`, `Views/Home/Index.cshtml`, `wwwroot/css/site.css` |
| №2 | Новий пункт меню «Каталог», окремий контролер+представлення, передача рядка/числа у view, клас-модель `Product`, передача моделі в обидва боки | `CatalogController`, `HomeController` (PromoMessage/DiscountPercent), `ContactController` (POST) |
| №3 | Командна розробка: `.gitignore`, README, структура під GitHub/Jira | цей файл, `JIRA_BOARD.md` |
| №4 | EF Core (SQLite), 3 пов'язані таблиці `Category–Product–Review`, міграція/ініціалізація, CRUD товарів, фільтрація | `Data/`, `ProductsController`, `ProductService` |
| №5 | Пошарова архітектура: шар сервісів (1 сервіс на контролер) | `Services/` + `Services/Interfaces/` |
| №6 | Усі методи async, 2 ролі `Admin`/`Customer`, розподіл функціоналу за ролями | `[Authorize(Roles=...)]`, `DbInitializer` |
| №7 | Кастомні (scaffolded) сторінки Identity, вхід за нікнеймом, спрощений пароль, реальне підтвердження пошти | `AccountController`, `ManageController`, `Views/Account/*` |

---

## Команди EF Core (за потреби справжніх міграцій замість EnsureCreated)

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
```
