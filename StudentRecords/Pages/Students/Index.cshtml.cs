using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentRecords.Data;
using StudentRecords.Infrastructure;
using StudentRecords.Models;

namespace StudentRecords.Pages.Students;

// Список студентів: пошук, фільтри (група, діапазон середнього балу), сортування за стовпцями
// і посторінкове виведення. Усі параметри передаються в рядку запиту (GET), тому будь-який стан
// списку можна додати в закладки або надіслати посиланням.
public class IndexModel : PageModel
{
    // Дозволені розміри сторінки; інші значення з адресного рядка замінюються на перше
    public static readonly int[] PageSizes = { 5, 10, 20 };

    private readonly AppDbContext _db;
    private readonly ILogger<IndexModel> _logger;
    private readonly IWebHostEnvironment _env;

    public IndexModel(AppDbContext db, ILogger<IndexModel> logger, IWebHostEnvironment env)
    {
        _db = db;
        _logger = logger;
        _env = env;
    }

    // ---------- Параметри з рядка запиту (SupportsGet = true — прив'язка і для GET) ----------

    // Текст пошуку: прізвище, ім'я або email
    [BindProperty(SupportsGet = true)] public string? SearchString { get; set; }

    // Фільтр за пов'язаною сутністю (null — «Усі групи»)
    [BindProperty(SupportsGet = true)] public int? GroupId { get; set; }

    // Додатковий фільтр: середній бал «від – до»
    [BindProperty(SupportsGet = true)] public double? GradeFrom { get; set; }
    [BindProperty(SupportsGet = true)] public double? GradeTo { get; set; }

    // Сортування: "" — прізвище ▲, name_desc — прізвище ▼, grade — бал ▲, grade_desc — бал ▼
    [BindProperty(SupportsGet = true)] public string? SortOrder { get; set; }

    [BindProperty(SupportsGet = true)] public int? PageIndex { get; set; }
    [BindProperty(SupportsGet = true)] public int? PageSize { get; set; }

    // Подання списку: table або cards
    [BindProperty(SupportsGet = true)] public string? View { get; set; }

    // ---------- Дані для представлення ----------

    // Значення sortOrder для посилань у заголовках: повторне клацання змінює напрям
    public string NameSort { get; private set; } = "";
    public string GradeSort { get; private set; } = "";

    public SelectList GroupOptions { get; private set; } = default!;
    public PaginatedList<Student> Students { get; private set; } = default!;

    // Підсумки за ВСІМА знайденими записами (а не лише за поточною сторінкою)
    public record Summary(double AvgGrade, decimal TotalScholarship, int Excellent);
    public Summary? Totals { get; private set; }

    // Згенерований SQL сторінки (показується лише в середовищі Development)
    public string? Sql { get; private set; }

    public bool IsCards => View == "cards";
    public bool HasFilter => !string.IsNullOrWhiteSpace(SearchString) || GroupId.HasValue || GradeFrom.HasValue || GradeTo.HasValue;

    public async Task OnGetAsync()
    {
        Normalize();

        NameSort = string.IsNullOrEmpty(SortOrder) ? "name_desc" : "";
        GradeSort = SortOrder == "grade" ? "grade_desc" : "grade";

        GroupOptions = new SelectList(
            await _db.Groups.AsNoTracking().OrderBy(g => g.Code).ToListAsync(),
            nameof(Group.Id), nameof(Group.Code), GroupId);

        // 1) фільтр  2) сортування  3) сторінка — запит лише будується, до бази нічого не надсилається
        var filtered = Filter(_db.Students.AsNoTracking().Include(s => s.Group));
        var sorted = Sort(filtered);

        // Тут виконуються два SQL-запити: COUNT(*) і вибір сторінки (OFFSET ... FETCH)
        Students = await PaginatedList<Student>.CreateAsync(sorted, PageIndex ?? 1, PageSize!.Value);
        PageIndex = Students.PageIndex;   // номер після обмеження діапазоном 1..TotalPages

        // Третій запит — агрегати за всім відфільтрованим набором (GroupBy за константою → один рядок)
        if (Students.TotalCount > 0)
        {
            Totals = await filtered
                .GroupBy(_ => 1)
                .Select(g => new Summary(
                    g.Average(s => s.AverageGrade),
                    g.Sum(s => s.Scholarship),
                    g.Count(s => s.AverageGrade >= 4.5)))
                .FirstAsync();
        }

        // ToQueryString() повертає SQL, який EF Core згенерує для запиту (з оголошенням параметрів), не виконуючи його
        var pageSql = sorted.Skip((Students.PageIndex - 1) * Students.PageSize).Take(Students.PageSize).ToQueryString();
        _logger.LogInformation("SQL сторінки Students/Index:\n{Sql}", pageSql);
        if (_env.IsDevelopment()) Sql = pageSql;
    }

    // Іменований обробник GET ?handler=Export: CSV з урахуванням пошуку, фільтрів і сортування (усі сторінки)
    public async Task<IActionResult> OnGetExportAsync()
    {
        Normalize();
        var list = await Sort(Filter(_db.Students.AsNoTracking().Include(s => s.Group))).ToListAsync();
        var sb = new StringBuilder();
        sb.AppendLine("Id;Прізвище;Ім'я;Група;Дата народження;Email;Телефон;Середній бал;Стипендія;Навчається");
        foreach (var s in list)
        {
            sb.AppendLine(string.Join(';',
                s.Id, Csv(s.LastName), Csv(s.FirstName), Csv(s.Group?.Code), s.BirthDate.ToString("dd.MM.yyyy"),
                Csv(s.Email), Csv(s.Phone), s.AverageGrade.ToString("F1"), s.Scholarship.ToString("F2"),
                s.IsActive ? "так" : "ні"));
        }

        // UTF-8 з BOM, щоб Excel правильно розпізнав кирилицю
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv; charset=utf-8", $"students_{DateTime.Now:yyyyMMdd_HHmm}.csv");
    }

    // Поточний стан списку як набір параметрів маршруту (порожні не передаються) з можливістю перевизначення.
    // Використовується в asp-all-route-data посилань сортування, навігації та перемикача подання,
    // тому жоден параметр не «губиться» під час переходів.
    public Dictionary<string, string> RouteValues(
        string? sortOrder = null, int? pageIndex = null, string? view = null, bool keepSort = true)
    {
        var values = new Dictionary<string, string>();
        void Put(string key, object? value)
        {
            var text = Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture);
            if (!string.IsNullOrEmpty(text)) values[key] = text;
        }

        Put("searchString", SearchString);
        Put("groupId", GroupId);
        Put("gradeFrom", GradeFrom);
        Put("gradeTo", GradeTo);
        Put("sortOrder", keepSort ? SortOrder : sortOrder);
        Put("pageSize", PageSize == PageSizes[0] ? null : PageSize);
        Put("pageIndex", (pageIndex ?? 1) == 1 ? null : pageIndex);
        Put("view", (view ?? View) == "cards" ? "cards" : null);
        return values;
    }

    // Стрілка ▲/▼ біля заголовка стовпця, за яким зараз відсортовано список
    public string SortIndicator(string column) => (column, SortOrder ?? "") switch
    {
        ("name", "") => "▲",
        ("name", "name_desc") => "▼",
        ("grade", "grade") => "▲",
        ("grade", "grade_desc") => "▼",
        _ => ""
    };

    // Приведення параметрів до допустимих значень: користувач може ввести в адресний рядок що завгодно
    private void Normalize()
    {
        SearchString = string.IsNullOrWhiteSpace(SearchString) ? null : SearchString.Trim();
        if (SortOrder is not ("name_desc" or "grade" or "grade_desc")) SortOrder = null;
        if (!PageSizes.Contains(PageSize ?? 0)) PageSize = PageSizes[0];
        if (View != "cards") View = null;

        // Діапазон балу: якщо «від» більше за «до» — міняємо місцями
        if (GradeFrom > GradeTo) (GradeFrom, GradeTo) = (GradeTo, GradeFrom);
    }

    // Поетапна побудова WHERE: кожна умова додається, лише якщо параметр заданий
    private IQueryable<Student> Filter(IQueryable<Student> query)
    {
        if (SearchString is { } q)
        {
            // Contains → LIKE N'%...%' (значення передається параметром, тому SQL-ін'єкція неможлива);
            // регістр не враховується завдяки колації бази
            query = query.Where(s =>
                s.LastName.Contains(q) ||
                s.FirstName.Contains(q) ||
                s.Email.Contains(q));
        }

        if (GroupId.HasValue)
            query = query.Where(s => s.GroupId == GroupId);

        if (GradeFrom.HasValue)
            query = query.Where(s => s.AverageGrade >= GradeFrom);

        if (GradeTo.HasValue)
            query = query.Where(s => s.AverageGrade <= GradeTo);

        return query;
    }

    // ORDER BY: основний ключ + додаткові (ThenBy), щоб порядок рядків був однозначним
    // і записи не «перескакували» між сторінками
    private IQueryable<Student> Sort(IQueryable<Student> query) => SortOrder switch
    {
        "name_desc" => query.OrderByDescending(s => s.LastName).ThenByDescending(s => s.FirstName).ThenBy(s => s.Id),
        "grade" => query.OrderBy(s => s.AverageGrade).ThenBy(s => s.LastName).ThenBy(s => s.Id),
        "grade_desc" => query.OrderByDescending(s => s.AverageGrade).ThenBy(s => s.LastName).ThenBy(s => s.Id),
        _ => query.OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ThenBy(s => s.Id)
    };

    // Екранування значення для CSV: лапки подвоюються, поле з «;», лапками або переносом береться в лапки
    private static string Csv(string? value)
    {
        if (string.IsNullOrEmpty(value)) return "";
        return value.IndexOfAny(new[] { ';', '"', '\n', '\r' }) >= 0
            ? $"\"{value.Replace("\"", "\"\"")}\""
            : value;
    }
}
