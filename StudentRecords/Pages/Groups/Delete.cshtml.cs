using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentRecords.Data;
using StudentRecords.Models;

namespace StudentRecords.Pages.Groups;

public class DeleteModel : PageModel
{
    private readonly AppDbContext _context;

    public DeleteModel(AppDbContext context) => _context = context;

    public Group Group { get; private set; } = default!;

    // Кількість студентів групи: якщо > 0, видалення заборонено (DeleteBehavior.Restrict)
    public int StudentCount { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var group = await _context.Groups.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        if (group == null) return NotFound();
        Group = group;
        StudentCount = await _context.Students.CountAsync(s => s.GroupId == id);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var group = await _context.Groups.FindAsync(id);
        if (group == null)
        {
            TempData["Error"] = "Групу вже видалено.";
            return RedirectToPage("./Index");
        }

        // Перевірка ПЕРЕД Remove: замість винятку SqlException (REFERENCE constraint) —
        // зрозуміле повідомлення. Студента могли додати, поки сторінка була відкрита, тому
        // перевіряємо саме в POST, а не лише у GET
        if (await _context.Students.AnyAsync(s => s.GroupId == id))
        {
            TempData["Error"] = $"Групу {group.Code} неможливо видалити: у ній є студенти. " +
                                "Спочатку переведіть їх до іншої групи або видаліть.";
            return RedirectToPage("./Details", new { id });
        }

        _context.Groups.Remove(group);
        await _context.SaveChangesAsync();
        TempData["Message"] = $"Групу {group.Code} видалено.";
        return RedirectToPage("./Index");
    }
}
