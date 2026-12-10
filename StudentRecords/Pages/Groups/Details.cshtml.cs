using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentRecords.Data;
using StudentRecords.Models;

namespace StudentRecords.Pages.Groups;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _context;

    public DetailsModel(AppDbContext context) => _context = context;

    public Group Group { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        // Група разом зі студентами (впорядкованими за прізвищем) — один SQL-запит з LEFT JOIN
        var group = await _context.Groups
            .AsNoTracking()
            .Include(g => g.Students.OrderBy(s => s.LastName).ThenBy(s => s.FirstName))
            .FirstOrDefaultAsync(m => m.Id == id);
        if (group == null) return NotFound();
        Group = group;
        return Page();
    }
}
