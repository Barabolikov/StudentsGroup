using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentRecords.Data;

namespace StudentRecords.Pages.Groups;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    // Рядок таблиці: лише потрібні поля + кількість студентів (проєкція, без завантаження самих студентів)
    public record GroupRow(int Id, string Code, string Specialty, int Course, string Curator, int StudentCount, int ActiveCount);

    public List<GroupRow> Rows { get; private set; } = new();

    public async Task OnGetAsync()
    {
        // Select з g.Students.Count EF Core перетворює на один SQL-запит з підзапитами COUNT(*)
        Rows = await _db.Groups
            .OrderBy(g => g.Course).ThenBy(g => g.Code)
            .Select(g => new GroupRow(g.Id, g.Code, g.Specialty, g.Course, g.Curator,
                g.Students.Count,
                g.Students.Count(s => s.IsActive)))
            .ToListAsync();
    }

    // Спроба видалити групу: демонструє DeleteBehavior.Restrict.
    // Якщо в групі є студенти, SQL Server відхиляє DELETE через обмеження зовнішнього ключа.
    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var group = await _db.Groups.FindAsync(id);
        if (group == null)
        {
            TempData["Message"] = "Групу не знайдено.";
            return RedirectToPage();
        }

        try
        {
            _db.Groups.Remove(group);
            await _db.SaveChangesAsync();
            TempData["Message"] = $"Групу {group.Code} видалено.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = $"Групу {group.Code} неможливо видалити: у ній є студенти (DeleteBehavior.Restrict).";
        }
        return RedirectToPage();
    }
}
