using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentRecords.Models;

namespace StudentRecords.Pages.Students;

public class DetailsModel : PageModel
{
    public Student Student { get; private set; } = default!;

    public Group? Group { get; private set; }

    public IActionResult OnGet(int id)
    {
        var s = StudentStore.Find(id);
        if (s == null) return NotFound();
        Student = s;
        Group = GroupStore.FindByCode(s.GroupName);
        return Page();
    }

    // Іменований обробник ?handler=ToggleActive: відрахувати / поновити студента,
    // після чого — перенаправлення на ту саму сторінку з параметром маршруту (PRG)
    public IActionResult OnPostToggleActive(int id)
    {
        var isActive = StudentStore.ToggleActive(id);
        if (isActive == null) return NotFound();
        TempData["Message"] = isActive.Value ? "Студента поновлено." : "Студента відраховано.";
        return RedirectToPage(new { id });
    }

    // Видалення зі сторінки деталей — після нього повертаємося до списку
    public IActionResult OnPostDelete(int id)
    {
        TempData["Message"] = StudentStore.Remove(id) ? "Запис видалено." : "Запис не знайдено.";
        return RedirectToPage("Index");
    }
}
