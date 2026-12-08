# Облік студентів групи (StudentRecords)

Наскрізний навчальний проєкт практикуму 2 «Розроблення веб-застосунків на платформі ASP.NET Core Razor Pages»
(дисципліна «Навчальна практика 1», ОК32).

- **Предметна область:** облік академічних груп і студентів.
- **Сутності:** `Student` (основна), `Group` (довідкова, пов'язана).
- **Автор:** _вкажіть прізвище та ім'я_
- **Варіант:** наскрізний приклад з інструкцій («Облік студентів групи»).

## Структура репозиторію

| Шлях | Призначення |
|------|-------------|
| `static/` | День 1: статичні HTML-сторінки та `site.css` |
| `reports/`, `doc/` | Звіти та інструкції — зберігаються лише локально (у `.gitignore`, у репозиторій не потрапляють) |
| `StudentsGroup.slnx` | Рішення Visual Studio |
| `StudentRecords/` | Проєкт ASP.NET Core Web App (Razor Pages), .NET 10 |
| `StudentRecords/Data/` | `AppDbContext`, тестові дані `SeedData`, ініціалізатор `DbInitializer` (день 6) |
| `StudentRecords/Migrations/` | Міграції EF Core: `InitialCreate`, `AddStudentCreatedAt` |

## Запуск

Потрібен SQL Server Express LocalDB (компонент Visual Studio). База `StudentRecordsDb` створюється і заповнюється
тестовими даними автоматично під час першого запуску (`DbInitializer` → `Database.Migrate()`), або вручну:

```
cd StudentRecords
dotnet ef database update      # або Update-Database у Package Manager Console
dotnet run --launch-profile https
```
або Ctrl+F5 у Visual Studio. Адреси профілів (`Properties/launchSettings.json`):
`http` — http://localhost:5052, `https` — https://localhost:7027.

## Карта сайту

| Сторінка | URL | Файл |
|----------|-----|------|
| Головна | `/` | `Pages/Index.cshtml` |
| Про нас (час сервера) | `/About` | `Pages/About.cshtml` |
| Контакти | `/Contacts` | `Pages/Contacts.cshtml` |
| Список студентів | `/Students`, `/Students/Index` | `Pages/Students/Index.cshtml` |
| Деталі студента (день 4) | `/Students/Details/{id:int}` | `Pages/Students/Details.cshtml` |
| Додати студента (дні 4–5) | `/Students/Create` | `Pages/Students/Create.cshtml` |
| Редагувати студента (день 5) | `/Students/Edit/{id:int}` | `Pages/Students/Edit.cshtml` |
| Експорт у CSV (день 4) | `/Students?handler=Export` | `Pages/Students/Index.cshtml.cs` |
| Набір року (обмеження маршруту) | `/Students/Year/{year:int:range(2000,2030)}` | `Pages/Students/Year.cshtml` |
| Довідник груп (день 3) | `/Groups` | `Pages/Groups/Index.cshtml` |
| Інформація про групу | `/Groups/Info/{name?}` | `Pages/Groups/Info.cshtml` |
| Конфіденційність | `/Privacy` | `Pages/Privacy.cshtml` |
| Тест обробки винятків | `/Test/Crash` | `Pages/Test/Crash.cshtml` |
| Сторінка помилки | `/Error` | `Pages/Error.cshtml` |
| Перевірка доступності | `/ping` | `Program.cs` (`app.MapGet`) |

## Що реалізовано (дні 1–6, рівень «Відмінно»)

| День | Тема | Основне |
|------|------|---------|
| 1 | HTTP, HTML5, CSS | Аналіз запитів, статичні сторінки з таблицею і формою, адаптивність, `pattern`, Git |
| 2 | Проєкт Razor Pages | Сторінки About/Contacts, маршрут `{name?}`, обмеження `{year:int:range(2000,2030)}`, middleware журналу запитів, `/ping`, Development vs Production |
| 3 | Razor + Bootstrap 5 | Модель `Student`, макет з `_Menu` (активний пункт), секція `Header`, таблиця/картки, умовне виділення, підсумки LINQ, головна з банером |
| 4 | PageModel, OnGet/OnPost | Сховище в пам'яті, Details (404), Create (PRG + TempData), видалення, `OnPostToggleActive`, пошук GET, експорт CSV, сторінка 404 |
| 5 | Валідація | Data Annotations українською, клієнтська валідація, унікальність, `IValidatableObject`, власні атрибути `NotInFuture` (з `IClientModelValidator`) і `AgeRange`, Edit + `_Form` |
| 6 | EF Core | SQL Server LocalDB, `Group` 1→N `Student` (`GroupId`), Fluent API: унікальні індекси `Groups.Code`, `Students.Email`, `DeleteBehavior.Restrict`; `HasData` (5 груп + 10 студентів), міграції `InitialCreate` і `AddStudentCreatedAt`, `DbInitializer`, журнал SQL; усі сторінки студентів і груп працюють з базою |
