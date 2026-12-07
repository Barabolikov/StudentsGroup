using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentRecords.Models;

namespace StudentRecords.Pages.Students;

// Спільна база для сторінок Create і Edit: одна властивість Student, список груп
// і додаткові (серверні) перевірки, які не можна описати атрибутами.
// Часткове представлення _Form.cshtml типізоване цим класом, тому імена полів
// мають префікс "Student." однаково на обох сторінках.
public abstract class StudentFormModel : PageModel
{
    [BindProperty]
    public Student Student { get; set; } = new();

    public SelectList GroupOptions => new(GroupStore.Codes, Student.GroupName);

    // Чи показувати перемикач «Навчається» (лише під час редагування)
    public virtual bool ShowActiveSwitch => false;

    protected void ValidateBusinessRules(int exceptId = 0)
    {
        // Група має існувати в довіднику (захист від підміни значення списку)
        if (!string.IsNullOrEmpty(Student.GroupName) && GroupStore.FindByCode(Student.GroupName) == null)
            ModelState.AddModelError("Student.GroupName", "Оберіть групу зі списку.");

        // Унікальність email — помилка прив'язується до поля
        if (StudentStore.EmailExists(Student.Email, exceptId))
            ModelState.AddModelError("Student.Email", "Студент з таким email уже зареєстрований.");

        // Унікальність особи — помилка рівня всієї форми (ключ string.Empty → asp-validation-summary)
        if (StudentStore.PersonExists(Student.LastName, Student.FirstName, Student.BirthDate, exceptId))
            ModelState.AddModelError(string.Empty,
                $"Студент {Student.LastName} {Student.FirstName} з датою народження {Student.BirthDate:dd.MM.yyyy} уже є в списку.");
    }

    protected void Normalize()
    {
        Student.LastName = Student.LastName?.Trim() ?? "";
        Student.FirstName = Student.FirstName?.Trim() ?? "";
        Student.Email = Student.Email?.Trim() ?? "";
        Student.Phone = string.IsNullOrWhiteSpace(Student.Phone) ? null : Student.Phone.Trim();
    }
}
