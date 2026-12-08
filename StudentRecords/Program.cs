// Підключаємо простір імен для роботи з культурами (формат чисел і дат)
using System.Globalization;
// Підключаємо простір імен для налаштування локалізації запитів (RequestCulture)
using Microsoft.AspNetCore.Localization;
// Підключаємо простори імен для налаштування кодування тексту в HTML (щоб кирилиця не перетворювалась на &#x...;)
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.Extensions.WebEncoders;
// EF Core: контекст бази даних і провайдер SQL Server
using Microsoft.EntityFrameworkCore;
using StudentRecords.Data;

// Створюємо будівельник застосунку: читає appsettings.json, змінні середовища, аргументи командного рядка, налаштовує журналювання і Kestrel
var builder = WebApplication.CreateBuilder(args);

// ---------- Реєстрація сервісів у контейнері залежностей (DI) ----------

// Додаємо сервіси Razor Pages (маршрутизація сторінок, тег-хелпери, прив'язка моделей, антифорджері-токени)
builder.Services.AddRazorPages()
    // Налаштовуємо прив'язку моделей і валідацію
    .AddMvcOptions(options =>
    {
        // Не додавати неявний [Required] для non-nullable рядків: обов'язковість задаємо явно (з українськими повідомленнями)
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
        // Українські тексти помилок прив'язки (наприклад, у числове поле введено літери)
        var messages = options.ModelBindingMessageProvider;
        messages.SetValueMustBeANumberAccessor(field => $"Поле «{field}» має бути числом.");
        messages.SetAttemptedValueIsInvalidAccessor((value, field) => $"Значення «{value}» некоректне для поля «{field}».");
        messages.SetValueIsInvalidAccessor(value => $"Значення «{value}» некоректне.");
        // Порожнє значення для non-nullable типу (int, double, DateTime): аргумент — введене значення, а не назва поля
        messages.SetValueMustNotBeNullAccessor(_ => "Заповніть це поле.");
        messages.SetMissingBindRequiredValueAccessor(field => $"Не передано значення для поля «{field}».");
        messages.SetMissingKeyOrValueAccessor(() => "Значення обов'язкове.");
        messages.SetMissingRequestBodyRequiredValueAccessor(() => "Тіло запиту не може бути порожнім.");
        messages.SetNonPropertyAttemptedValueIsInvalidAccessor(value => $"Значення «{value}» некоректне.");
        messages.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Значення некоректне.");
        messages.SetUnknownValueIsInvalidAccessor(field => $"Некоректне значення поля «{field}».");
        messages.SetNonPropertyValueMustBeANumberAccessor(() => "Поле має бути числом.");
    });

// Дозволяємо HTML-кодувальнику залишати всі символи Unicode (зокрема кирилицю) без перетворення на числові посилання
builder.Services.Configure<WebEncoderOptions>(options =>
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

// Реєструємо контекст бази даних (час життя Scoped — один екземпляр на запит).
// Рядок підключення читається з appsettings.json → ConnectionStrings:DefaultConnection
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Культура застосунку: українська (дати dd.MM.yyyy, пробіл між розрядами), але з десятковою КРАПКОЮ,
// щоб числа однаково розуміли браузер (input type=number, jQuery Validation) і сервер (прив'язка моделі)
var appCulture = (CultureInfo)CultureInfo.GetCultureInfo("uk-UA").Clone();
// Замінюємо десяткову кому на крапку для чисел і грошових сум
appCulture.NumberFormat.NumberDecimalSeparator = appCulture.NumberFormat.CurrencyDecimalSeparator = ".";

// Будуємо застосунок: після цього рядка набір сервісів зафіксовано, далі налаштовується конвеєр обробки запитів (middleware)
var app = builder.Build();

// Застосовуємо міграції і заповнюємо порожні таблиці тестовими даними (DbInitializer, рівень 3).
// Контекст — Scoped-сервіс, тому отримуємо його з окремої області (scope), а не з кореневого контейнера
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbInitializer.Seed(db, app.Logger);
}

// ---------- Конвеєр обробки HTTP-запитів (порядок має значення) ----------

// Власний middleware: вимірює час обробки запиту і записує в журнал метод, шлях, код стану та тривалість
app.Use(async (context, next) =>
{
    // Запускаємо секундомір перед передаванням запиту далі по конвеєру
    var sw = System.Diagnostics.Stopwatch.StartNew();
    // Передаємо керування наступному компоненту конвеєра і чекаємо, поки відповідь буде сформована
    await next(context);
    // Після повернення керування записуємо в журнал результат обробки
    app.Logger.LogInformation("{Method} {Path}{Query} -> {Status} ({Ms} мс)",
        context.Request.Method, context.Request.Path, context.Request.QueryString,
        context.Response.StatusCode, sw.ElapsedMilliseconds);
});

// Встановлюємо культуру для кожного запиту (впливає на ToString("N2"), прив'язку чисел і дат)
app.UseRequestLocalization(new RequestLocalizationOptions
{
    // Культура за замовчуванням — налаштована вище українська
    DefaultRequestCulture = new RequestCulture(appCulture),
    // Підтримувані культури форматування (числа, дати)
    SupportedCultures = new[] { appCulture },
    // Підтримувані культури інтерфейсу (ресурси повідомлень)
    SupportedUICultures = new[] { appCulture }
});

// Якщо середовище НЕ Development (тобто Production або Staging)
if (!app.Environment.IsDevelopment())
{
    // Перехоплюємо необроблені винятки і показуємо дружню сторінку /Error замість деталей помилки
    app.UseExceptionHandler("/Error");
    // Додаємо заголовок Strict-Transport-Security, щоб браузер звертався до сайту лише через HTTPS (за замовчуванням 30 днів)
    app.UseHsts();
}

// Для відповідей з кодом помилки без тіла (404 тощо) повторно виконуємо конвеєр для сторінки /StatusCode/{код}
app.UseStatusCodePagesWithReExecute("/StatusCode/{0}");

// Перенаправляємо запити HTTP на HTTPS (код стану 307 Temporary Redirect)
app.UseHttpsRedirection();

// Визначаємо, якій кінцевій точці (сторінці Razor або MapGet) відповідає запит
app.UseRouting();

// Перевіряємо права доступу до кінцевої точки (у проєкті поки без автентифікації)
app.UseAuthorization();

// Віддаємо статичні файли з wwwroot (CSS, JS, зображення) з оптимізацією: стиснення, ETag, кешування
app.MapStaticAssets();

// Мінімальна кінцева точка без сторінки: GET /ping повертає текст з поточним часом сервера
app.MapGet("/ping", () => $"pong {DateTime.Now:HH:mm:ss}");

// Реєструємо всі сторінки Razor з папки Pages як кінцеві точки і прив'язуємо до них оптимізовані статичні ресурси
app.MapRazorPages()
   .WithStaticAssets();

// Запускаємо веб-сервер Kestrel і починаємо приймати запити (виклик блокує потік до зупинки застосунку)
app.Run();
