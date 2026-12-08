using Microsoft.AspNetCore.Mvc;
using StudentRecords.Data;

namespace StudentRecords.Pages.Students;

public class CreateModel : StudentFormModel
{
    public CreateModel(AppDbContext db) : base(db)
    {
    }

    public async Task OnGetAsync()
    {
        Student.BirthDate = new DateTime(2007, 1, 1);
        Student.AverageGrade = 4.0;
        await LoadGroupsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Новий студент завжди «навчається»: значення з запиту ігнорується (захист від overposting)
        Student.IsActive = true;
        ModelState.Remove("Student.IsActive");
        // Ідентифікатор призначає база (IDENTITY)
        Student.Id = 0;

        // 1. Перевірка атрибутів Data Annotations і IValidatableObject (виконана під час прив'язки)
        if (!ModelState.IsValid)
        {
            await LoadGroupsAsync();
            return Page();
        }

        // 2. Додаткові перевірки, які потребують даних з бази
        Normalize();
        await ValidateBusinessRulesAsync();
        if (!ModelState.IsValid)
        {
            await LoadGroupsAsync();
            return Page();
        }

        Student.CreatedAt = DateTime.Now;
        Db.Students.Add(Student);           // стан Added
        await Db.SaveChangesAsync();        // INSERT ... ; Student.Id отримує значення з бази
        TempData["Message"] = $"Студента {Student.LastName} {Student.FirstName} додано.";
        return RedirectToPage("Index");     // Post-Redirect-Get
    }
}
