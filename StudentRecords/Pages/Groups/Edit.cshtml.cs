using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentRecords.Data;
using StudentRecords.Models;

namespace StudentRecords.Pages.Groups;

public class EditModel : PageModel
{
    private readonly AppDbContext _context;

    public EditModel(AppDbContext context) => _context = context;

    [BindProperty]
    public Group Group { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var group = await _context.Groups.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        if (group == null) return NotFound();
        Group = group;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        // Замість згенерованого Attach(Group).State = EntityState.Modified (оновлює ВСІ стовпці
        // значеннями з запиту) — завантаження запису і TryUpdateModelAsync з переліком дозволених полів
        var group = await _context.Groups.FindAsync(id);
        if (group == null)
        {
            TempData["Error"] = "Групу не знайдено: можливо, її вже видалено.";
            return RedirectToPage("./Index");
        }

        if (!await TryUpdateModelAsync(group, "Group",
                g => g.Code, g => g.Specialty, g => g.Course, g => g.Curator))
        {
            Group = group;
            return Page();
        }

        group.Code = group.Code.Trim().ToUpperInvariant();
        if (await _context.Groups.AnyAsync(g => g.Id != id && g.Code == group.Code))
        {
            ModelState.AddModelError("Group.Code", $"Група з шифром «{group.Code}» уже існує.");
            Group = group;
            return Page();
        }

        await _context.SaveChangesAsync();    // UPDATE лише змінених стовпців
        TempData["Message"] = $"Зміни для групи {group.Code} збережено.";
        return RedirectToPage("./Index");
    }
}
