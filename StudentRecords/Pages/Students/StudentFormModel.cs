using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentRecords.Data;
using StudentRecords.Models;

namespace StudentRecords.Pages.Students;

// Спільна база для сторінок Create і Edit: одна властивість Student, список груп з бази
// і додаткові (серверні) перевірки, які не можна описати атрибутами.
// Часткове представлення _Form.cshtml типізоване цим класом, тому імена полів
// мають префікс "Student." однаково на обох сторінках.
public abstract class StudentFormModel : PageModel
{
    protected readonly AppDbContext Db;

    protected StudentFormModel(AppDbContext db) => Db = db;

    [BindProperty]
    public Student Student { get; set; } = new();

    // Список вибору групи: значення — GroupId, текст — шифр групи
    public SelectList GroupOptions { get; private set; } = default!;

    // Чи показувати перемикач «Навчається» (лише під час редагування)
    public virtual bool ShowActiveSwitch => false;

    // Заповнює список груп; викликається перед кожним поверненням Page()
    protected async Task LoadGroupsAsync()
    {
        var groups = await Db.Groups.AsNoTracking().OrderBy(g => g.Code).ToListAsync();
        GroupOptions = new SelectList(groups, nameof(Group.Id), nameof(Group.Code), Student.GroupId);
    }

    protected async Task ValidateBusinessRulesAsync(int exceptId = 0)
    {
        // Група має існувати в довіднику (захист від підміни значення списку)
        if (Student.GroupId > 0 && !await Db.Groups.AnyAsync(g => g.Id == Student.GroupId))
            ModelState.AddModelError("Student.GroupId", "Оберіть групу зі списку.");

        // Унікальність email — помилка прив'язується до поля (у базі також є унікальний індекс)
        if (await Db.Students.AnyAsync(s => s.Id != exceptId && s.Email == Student.Email))
            ModelState.AddModelError("Student.Email", "Студент з таким email уже зареєстрований.");

        // Унікальність особи — помилка рівня всієї форми (ключ string.Empty → asp-validation-summary)
        if (await Db.Students.AnyAsync(s => s.Id != exceptId &&
                                            s.LastName == Student.LastName &&
                                            s.FirstName == Student.FirstName &&
                                            s.BirthDate == Student.BirthDate.Date))
            ModelState.AddModelError(string.Empty,
                $"Студент {Student.LastName} {Student.FirstName} з датою народження {Student.BirthDate:dd.MM.yyyy} уже є в списку.");
    }

    protected void Normalize()
    {
        Student.LastName = Student.LastName?.Trim() ?? "";
        Student.FirstName = Student.FirstName?.Trim() ?? "";
        Student.Email = Student.Email?.Trim() ?? "";
        Student.Phone = string.IsNullOrWhiteSpace(Student.Phone) ? null : Student.Phone.Trim();
        Student.BirthDate = Student.BirthDate.Date;
    }
}
