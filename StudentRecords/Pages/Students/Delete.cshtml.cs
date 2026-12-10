using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentRecords.Data;
using StudentRecords.Models;

namespace StudentRecords.Pages.Students;

// Сторінка підтвердження видалення: GET показує запис, POST видаляє.
// Видалення виконується лише методом POST (з антифорджері-токеном): GET-посилання
// могли б «натиснути» пошукові роботи або попереднє завантаження браузера.
public class DeleteModel : PageModel
{
    private readonly AppDbContext _db;

    public DeleteModel(AppDbContext db) => _db = db;

    // Прив'язуємо лише маркер паралельності, а не всього студента
    [BindProperty]
    public byte[]? RowVersion { get; set; }

    public Student Student { get; private set; } = default!;

    // Повідомлення, якщо запис змінили, поки користувач дивився на сторінку підтвердження
    public string? ConcurrencyMessage { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var s = await _db.Students.AsNoTracking().Include(x => x.Group).FirstOrDefaultAsync(x => x.Id == id);
        if (s == null) return NotFound();
        Student = s;
        RowVersion = s.RowVersion;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var s = await _db.Students.FindAsync(id);
        if (s == null)
        {
            TempData["Error"] = "Запис уже видалено.";
            return RedirectToPage("Index");
        }

        // DELETE FROM [Students] WHERE [Id] = @id AND [RowVersion] = @original
        _db.Entry(s).Property(x => x.RowVersion).OriginalValue = RowVersion;
        _db.Students.Remove(s);
        try
        {
            await _db.SaveChangesAsync();
            TempData["Message"] = $"Студента {s.LastName} {s.FirstName} видалено.";
            return RedirectToPage("Index");
        }
        catch (DbUpdateConcurrencyException)
        {
            // Запис змінено після відкриття сторінки: показуємо актуальні дані і просимо підтвердити ще раз
            _db.ChangeTracker.Clear();
            var fresh = await _db.Students.AsNoTracking().Include(x => x.Group).FirstOrDefaultAsync(x => x.Id == id);
            if (fresh == null)
            {
                TempData["Error"] = "Запис уже видалено іншим користувачем.";
                return RedirectToPage("Index");
            }
            Student = fresh;
            RowVersion = fresh.RowVersion;
            ModelState.Remove(nameof(RowVersion));
            ConcurrencyMessage = "Поки ви переглядали сторінку, запис змінив інший користувач. " +
                                 "Перевірте актуальні дані і підтвердьте видалення ще раз.";
            return Page();
        }
    }
}
