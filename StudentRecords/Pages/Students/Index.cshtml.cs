using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentRecords.Data;
using StudentRecords.Models;

namespace StudentRecords.Pages.Students;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    // Контекст бази даних передає контейнер залежностей (впровадження через конструктор)
    public IndexModel(AppDbContext db) => _db = db;

    public List<Student> Students { get; private set; } = new();

    // Рядок пошуку з форми GET (?Search=...): SupportsGet дозволяє прив'язку для GET-запитів
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public async Task OnGetAsync()
    {
        Students = await Query(Search).ToListAsync();
    }

    // Іменований обробник POST ?handler=Delete: видалення запису і перенаправлення (PRG)
    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var student = await _db.Students.FindAsync(id);
        if (student != null)
        {
            _db.Students.Remove(student);
            await _db.SaveChangesAsync();
        }
        TempData["Message"] = student != null ? "Запис видалено." : "Запис не знайдено.";
        return RedirectToPage();
    }

    // Іменований обробник GET ?handler=Export: вивантаження списку (з урахуванням пошуку) у CSV
    public async Task<IActionResult> OnGetExportAsync()
    {
        var list = await Query(Search).ToListAsync();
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

    // Запит до бази: Include підтягує пов'язану групу одним SQL-запитом (LEFT/INNER JOIN),
    // фільтр і сортування виконуються на сервері БД (WHERE ... LIKE, ORDER BY).
    // AsNoTracking — дані лише для читання, контекст не відстежує зміни (швидше).
    private IQueryable<Student> Query(string? search)
    {
        var query = _db.Students
            .AsNoTracking()
            .Include(s => s.Group)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var q = search.Trim();
            // Contains перетворюється на LIKE N'%...%'; порівняння без урахування регістру задає колація бази
            query = query.Where(s =>
                s.LastName.Contains(q) ||
                s.FirstName.Contains(q) ||
                s.Email.Contains(q) ||
                s.Group!.Code.Contains(q));
        }

        return query.OrderBy(s => s.LastName).ThenBy(s => s.FirstName);
    }

    // Екранування значення для CSV: лапки подвоюються, поле з «;», лапками або переносом береться в лапки
    private static string Csv(string? value)
    {
        if (string.IsNullOrEmpty(value)) return "";
        return value.IndexOfAny(new[] { ';', '"', '\n', '\r' }) >= 0
            ? $"\"{value.Replace("\"", "\"\"")}\""
            : value;
    }
}
