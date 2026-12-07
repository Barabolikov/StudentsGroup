using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentRecords.Models;

namespace StudentRecords.Pages.Students;

public class CreateModel : PageModel
{
    [BindProperty]
    public Student Student { get; set; } = new() { BirthDate = new DateTime(2007, 1, 1), AverageGrade = 4.0 };

    // Елементи списку вибору групи
    public SelectList GroupOptions => new(GroupStore.Codes);

    public void OnGet() { }

    public IActionResult OnPost()
    {
        // Обов'язкові перевірки (до появи атрибутів Data Annotations у дні 5)
        if (string.IsNullOrWhiteSpace(Student.LastName))
            ModelState.AddModelError("Student.LastName", "Вкажіть прізвище.");
        if (string.IsNullOrWhiteSpace(Student.FirstName))
            ModelState.AddModelError("Student.FirstName", "Вкажіть ім'я.");
        if (string.IsNullOrWhiteSpace(Student.Email))
            ModelState.AddModelError("Student.Email", "Вкажіть email.");
        if (GroupStore.FindByCode(Student.GroupName) == null)
            ModelState.AddModelError("Student.GroupName", "Оберіть групу зі списку.");
        if (Student.BirthDate > DateTime.Today)
            ModelState.AddModelError("Student.BirthDate", "Дата народження не може бути в майбутньому.");
        if (Student.AverageGrade < 1 || Student.AverageGrade > 5)
            ModelState.AddModelError("Student.AverageGrade", "Середній бал має бути від 1 до 5.");

        if (!ModelState.IsValid)
            return Page();                       // показуємо форму повторно з помилками

        StudentStore.Add(Student);
        TempData["Message"] = $"Студента {Student.LastName} {Student.FirstName} додано.";
        return RedirectToPage("Index");          // Post-Redirect-Get
    }
}
