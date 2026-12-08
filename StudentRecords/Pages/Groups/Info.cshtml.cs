using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentRecords.Data;
using StudentRecords.Models;

namespace StudentRecords.Pages.Groups;

public class InfoModel : PageModel
{
    private readonly AppDbContext _db;

    public InfoModel(AppDbContext db) => _db = db;

    public string? Name { get; private set; }

    public Group? Group { get; private set; }

    // Шифри всіх груп — для підказки, якщо шифр не вказано
    public List<string> Codes { get; private set; } = new();

    public async Task OnGetAsync(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            Codes = await _db.Groups.OrderBy(g => g.Code).Select(g => g.Code).ToListAsync();
            return;
        }

        Name = name;
        // Include зі сортуванням (filtered include): студенти групи впорядковані за прізвищем
        Group = await _db.Groups
            .AsNoTracking()
            .Include(g => g.Students.OrderBy(s => s.LastName).ThenBy(s => s.FirstName))
            .FirstOrDefaultAsync(g => g.Code == name);
    }
}
