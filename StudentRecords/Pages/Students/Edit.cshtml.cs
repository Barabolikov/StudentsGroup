using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentRecords.Data;

namespace StudentRecords.Pages.Students;

public class EditModel : StudentFormModel
{
    public EditModel(AppDbContext db) : base(db)
    {
    }

    public override bool ShowActiveSwitch => true;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        // AsNoTracking: сутність лише показується у формі, зміни зберігаються в OnPost
        var s = await Db.Students.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (s == null) return NotFound();
        Student = s;
        await LoadGroupsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var entity = await Db.Students.FindAsync(id);
        if (entity == null) return NotFound();
        // Ідентифікатор беремо з маршруту, а не з тіла форми
        Student.Id = id;

        if (!ModelState.IsValid)
        {
            await LoadGroupsAsync();
            return Page();
        }

        Normalize();
        await ValidateBusinessRulesAsync(exceptId: id);
        if (!ModelState.IsValid)
        {
            await LoadGroupsAsync();
            return Page();
        }

        // Переносимо лише редаговані поля у відстежувану сутність (захист від overposting);
        // SaveChanges згенерує UPDATE тільки для змінених стовпців
        entity.LastName = Student.LastName;
        entity.FirstName = Student.FirstName;
        entity.Email = Student.Email;
        entity.Phone = Student.Phone;
        entity.BirthDate = Student.BirthDate;
        entity.GroupId = Student.GroupId;
        entity.AverageGrade = Student.AverageGrade;
        entity.Scholarship = Student.Scholarship;
        entity.IsActive = Student.IsActive;
        await Db.SaveChangesAsync();

        TempData["Message"] = $"Зміни для {Student.LastName} {Student.FirstName} збережено.";
        return RedirectToPage("Details", new { id });
    }
}
