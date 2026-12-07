using Microsoft.AspNetCore.Mvc;

namespace StudentRecords.Pages.Students;

public class CreateModel : StudentFormModel
{
    public void OnGet()
    {
        Student.BirthDate = new DateTime(2007, 1, 1);
        Student.AverageGrade = 4.0;
    }

    public IActionResult OnPost()
    {
        // Новий студент завжди «навчається»: значення з запиту ігнорується (захист від overposting)
        Student.IsActive = true;
        ModelState.Remove("Student.IsActive");

        // 1. Перевірка атрибутів Data Annotations і IValidatableObject (виконана під час прив'язки)
        if (!ModelState.IsValid) return Page();

        // 2. Додаткові перевірки, які потребують даних сховища
        Normalize();
        ValidateBusinessRules();
        if (!ModelState.IsValid) return Page();

        Models.StudentStore.Add(Student);
        TempData["Message"] = $"Студента {Student.LastName} {Student.FirstName} додано.";
        return RedirectToPage("Index");          // Post-Redirect-Get
    }
}
