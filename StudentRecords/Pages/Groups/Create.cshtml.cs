using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentRecords.Data;
using StudentRecords.Models;

namespace StudentRecords.Pages.Groups;

// Згенеровано scaffolding (Razor Pages using Entity Framework (CRUD)) і доопрацьовано:
// українські тексти, перевірка унікальності шифру, TempData-повідомлення
public class CreateModel : PageModel
{
    private readonly AppDbContext _context;

    public CreateModel(AppDbContext context) => _context = context;

    [BindProperty]
    public Group Group { get; set; } = new() { Course = 1 };

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Group.Id = 0;                         // ключ призначає база (IDENTITY)
        if (!ModelState.IsValid) return Page();

        Group.Code = Group.Code.Trim().ToUpperInvariant();
        // Унікальний індекс IX_Groups_Code є і в базі, але зрозуміле повідомлення дає лише перевірка в коді
        if (await _context.Groups.AnyAsync(g => g.Code == Group.Code))
        {
            ModelState.AddModelError("Group.Code", $"Група з шифром «{Group.Code}» уже існує.");
            return Page();
        }

        _context.Groups.Add(Group);
        await _context.SaveChangesAsync();
        TempData["Message"] = $"Групу {Group.Code} створено.";
        return RedirectToPage("./Index");
    }
}
