using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentRecords.Data;
using StudentRecords.Models;

namespace StudentRecords.Pages.Students;

public class EditModel : StudentFormModel
{
    public EditModel(AppDbContext db) : base(db)
    {
    }

    public override bool ShowActiveSwitch => true;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        // AsNoTracking: сутність лише показується у формі, зміни зберігаються в OnPost.
        // Разом з даними у форму потрапляє і RowVersion (приховане поле) — «версія», яку бачив користувач
        var s = await Db.Students.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (s == null) return NotFound();
        Student = s;
        await LoadGroupsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        // 1. Завантажуємо запис з бази (контекст починає його відстежувати).
        //    Ідентифікатор беремо з маршруту, а не з тіла форми
        var entity = await Db.Students.FindAsync(id);
        if (entity == null)
        {
            TempData["Error"] = "Запис не знайдено: можливо, його вже видалив інший користувач.";
            return RedirectToPage("Index");
        }

        // 2. Початкове значення маркера паралельності — з прихованого поля форми.
        //    Саме воно потрапить в умову UPDATE ... WHERE [Id] = @id AND [RowVersion] = @original
        Db.Entry(entity).Property(s => s.RowVersion).OriginalValue = Student.RowVersion;

        // 3. Захист від overposting: у сутність переносяться ЛИШЕ перелічені властивості.
        //    Id, CreatedAt, RowVersion з запиту ігноруються, навіть якщо їх додати у форму вручну
        if (!await TryUpdateModelAsync(entity, "Student",
                s => s.LastName, s => s.FirstName, s => s.Email, s => s.Phone,
                s => s.BirthDate, s => s.GroupId, s => s.AverageGrade, s => s.Scholarship,
                s => s.IsActive))
        {
            return await RedisplayAsync(entity);
        }

        // 4. Перевірки з використанням бази (унікальність email і особи, існування групи)
        Student = entity;
        Normalize();
        await ValidateBusinessRulesAsync(exceptId: id);
        if (!ModelState.IsValid)
        {
            return await RedisplayAsync(entity);
        }

        // 5. Збереження з контролем паралельних змін
        try
        {
            await Db.SaveChangesAsync();
            TempData["Message"] = $"Зміни для {entity.LastName} {entity.FirstName} збережено.";
            return RedirectToPage("Details", new { id });
        }
        catch (DbUpdateConcurrencyException ex)
        {
            // UPDATE не змінив жодного рядка: RowVersion у базі вже інший (або запис видалено)
            var entry = ex.Entries.Single();
            var dbValues = await entry.GetDatabaseValuesAsync();
            if (dbValues == null)
            {
                TempData["Error"] = "Запис не збережено: його видалив інший користувач.";
                return RedirectToPage("Index");
            }

            var current = (Student)dbValues.ToObject();
            await AddConcurrencyErrorsAsync(current);

            // Нове значення маркера: якщо користувач ще раз натисне «Зберегти», його зміни
            // свідомо перезапишуть чужі (ModelState.Remove — щоб приховане поле взяло нове значення)
            entity.RowVersion = current.RowVersion;
            ModelState.Remove("Student.RowVersion");
            return await RedisplayAsync(entity);
        }
    }

    // Повторний показ форми: введені значення беруться з ModelState, список груп — з бази
    private async Task<IActionResult> RedisplayAsync(Student entity)
    {
        Student = entity;
        await LoadGroupsAsync();
        return Page();
    }

    // Повідомлення про конфлікт: загальне (над формою) і біля кожного поля, яке змінив інший користувач
    private async Task AddConcurrencyErrorsAsync(Student db)
    {
        ModelState.AddModelError(string.Empty,
            "Запис змінив інший користувач після того, як ви відкрили форму. " +
            "Нижче показано поточні значення з бази. Щоб зберегти ваші дані, натисніть «Зберегти зміни» ще раз, " +
            "щоб відмовитися — «Скасувати».");

        void Diff(string field, object? mine, object? theirs, string? shown = null)
        {
            if (!Equals(mine, theirs))
                ModelState.AddModelError($"Student.{field}", $"Поточне значення в базі: {shown ?? theirs?.ToString() ?? "—"}");
        }

        Diff(nameof(Student.LastName), Student.LastName, db.LastName);
        Diff(nameof(Student.FirstName), Student.FirstName, db.FirstName);
        Diff(nameof(Student.Email), Student.Email, db.Email);
        Diff(nameof(Student.Phone), Student.Phone, db.Phone);
        Diff(nameof(Student.BirthDate), Student.BirthDate.Date, db.BirthDate.Date, db.BirthDate.ToString("dd.MM.yyyy"));
        Diff(nameof(Student.AverageGrade), Student.AverageGrade, db.AverageGrade, db.AverageGrade.ToString("F1"));
        Diff(nameof(Student.Scholarship), Student.Scholarship, db.Scholarship, db.Scholarship.ToString("N2"));
        Diff(nameof(Student.IsActive), Student.IsActive, db.IsActive, db.IsActive ? "навчається" : "відраховано");
        if (Student.GroupId != db.GroupId)
        {
            var code = await Db.Groups.Where(g => g.Id == db.GroupId).Select(g => g.Code).FirstOrDefaultAsync();
            ModelState.AddModelError("Student.GroupId", $"Поточне значення в базі: {code}");
        }
    }
}
