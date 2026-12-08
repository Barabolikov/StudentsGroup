using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentRecords.Data;
using StudentRecords.Models;

namespace StudentRecords.Pages.Students;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _db;

    public DetailsModel(AppDbContext db) => _db = db;

    public Student Student { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        // Студент разом із групою (Include); null → 404
        var s = await _db.Students
            .AsNoTracking()
            .Include(x => x.Group)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (s == null) return NotFound();
        Student = s;
        return Page();
    }

    // Іменований обробник ?handler=ToggleActive: відрахувати / поновити студента,
    // після чого — перенаправлення на ту саму сторінку з параметром маршруту (PRG)
    public async Task<IActionResult> OnPostToggleActiveAsync(int id)
    {
        var s = await _db.Students.FindAsync(id);
        if (s == null) return NotFound();
        // Контекст відстежує завантажену сутність: SaveChanges згенерує UPDATE лише для зміненого стовпця
        s.IsActive = !s.IsActive;
        await _db.SaveChangesAsync();
        TempData["Message"] = s.IsActive ? "Студента поновлено." : "Студента відраховано.";
        return RedirectToPage(new { id });
    }

    // Видалення зі сторінки деталей — після нього повертаємося до списку
    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var s = await _db.Students.FindAsync(id);
        if (s != null)
        {
            _db.Students.Remove(s);
            await _db.SaveChangesAsync();
        }
        TempData["Message"] = s != null ? "Запис видалено." : "Запис не знайдено.";
        return RedirectToPage("Index");
    }
}
