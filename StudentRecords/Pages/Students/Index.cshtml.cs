using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentRecords.Models;

namespace StudentRecords.Pages.Students;

public class IndexModel : PageModel
{
    public List<Student> Students { get; private set; } = new();

    // Рядок пошуку з форми GET (?Search=...): SupportsGet дозволяє прив'язку для GET-запитів
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public void OnGet()
    {
        Students = Filter(StudentStore.GetAll(), Search);
    }

    // Іменований обробник POST ?handler=Delete: видалення запису і перенаправлення (PRG)
    public IActionResult OnPostDelete(int id)
    {
        TempData["Message"] = StudentStore.Remove(id) ? "Запис видалено." : "Запис не знайдено.";
        return RedirectToPage();
    }

    // Іменований обробник GET ?handler=Export: вивантаження списку (з урахуванням пошуку) у CSV
    public IActionResult OnGetExport()
    {
        var list = Filter(StudentStore.GetAll(), Search);
        var sb = new StringBuilder();
        sb.AppendLine("Id;Прізвище;Ім'я;Група;Дата народження;Email;Телефон;Середній бал;Стипендія;Навчається");
        foreach (var s in list)
        {
            sb.AppendLine(string.Join(';',
                s.Id, Csv(s.LastName), Csv(s.FirstName), Csv(s.GroupName), s.BirthDate.ToString("dd.MM.yyyy"),
                Csv(s.Email), Csv(s.Phone), s.AverageGrade.ToString("F1"), s.Scholarship.ToString("F2"),
                s.IsActive ? "так" : "ні"));
        }

        // UTF-8 з BOM, щоб Excel правильно розпізнав кирилицю
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv; charset=utf-8", $"students_{DateTime.Now:yyyyMMdd_HHmm}.csv");
    }

    private static List<Student> Filter(List<Student> all, string? search)
    {
        if (string.IsNullOrWhiteSpace(search)) return all;
        var q = search.Trim();
        return all.Where(s =>
                s.LastName.Contains(q, StringComparison.CurrentCultureIgnoreCase) ||
                s.FirstName.Contains(q, StringComparison.CurrentCultureIgnoreCase) ||
                s.Email.Contains(q, StringComparison.CurrentCultureIgnoreCase) ||
                s.GroupName.Contains(q, StringComparison.CurrentCultureIgnoreCase))
            .ToList();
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
