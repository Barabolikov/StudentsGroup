using Microsoft.EntityFrameworkCore;

namespace StudentRecords.Data;

// Ініціалізатор бази під час запуску застосунку (рівень 3):
// 1) застосовує міграції, яких ще немає в базі (аналог Update-Database);
// 2) якщо таблиці порожні (наприклад, усі записи видалили вручну), заповнює їх тестовими даними.
// На відміну від HasData, тут можна використовувати будь-який код (DateTime.Now, читання файлів тощо),
// а ідентифікатори призначає SQL Server (IDENTITY).
public static class DbInitializer
{
    public static void Seed(AppDbContext db, ILogger logger)
    {
        db.Database.Migrate();

        if (!db.Groups.Any())
        {
            // Id не задаємо — його згенерує база
            foreach (var g in SeedData.Groups)
                db.Groups.Add(new() { Code = g.Code, Specialty = g.Specialty, Course = g.Course, Curator = g.Curator });
            db.SaveChanges();
            logger.LogInformation("DbInitializer: додано {Count} груп", db.Groups.Count());
        }

        if (!db.Students.Any())
        {
            // Зв'язуємо студентів з групами за шифром: після повторного заповнення Id груп можуть відрізнятися від 1..5
            var codeById = SeedData.Groups.ToDictionary(g => g.Id, g => g.Code);
            var groupByCode = db.Groups.ToDictionary(g => g.Code);
            foreach (var s in SeedData.Students)
            {
                s.Id = 0;
                s.Group = groupByCode[codeById[s.GroupId]];
                s.CreatedAt = DateTime.Now;
                db.Students.Add(s);
            }
            db.SaveChanges();
            logger.LogInformation("DbInitializer: додано {Count} студентів", db.Students.Count());
        }
    }
}
