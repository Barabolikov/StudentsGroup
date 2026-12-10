using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentRecords.Data;

namespace StudentRecords.Pages.Reports;

// Статистика за групами і курсами: запити GroupBy виконуються на сервері БД (GROUP BY + COUNT/AVG/SUM),
// у застосунок повертаються лише підсумкові рядки, а не всі студенти.
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public IndexModel(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    public record GroupStat(int GroupId, string Code, string Specialty, int Course,
        int Count, int Active, int Excellent, double AvgGrade, double MaxGrade, decimal TotalScholarship);

    public record CourseStat(int Course, int Count, double AvgGrade, decimal TotalScholarship);

    public List<GroupStat> ByGroup { get; private set; } = new();
    public List<CourseStat> ByCourse { get; private set; } = new();

    // Групи, у яких немає жодного студента (GroupBy за студентами їх не повертає)
    public List<string> EmptyGroups { get; private set; } = new();

    public int TotalStudents => ByGroup.Sum(g => g.Count);
    public decimal TotalScholarship => ByGroup.Sum(g => g.TotalScholarship);
    public double OverallAvg { get; private set; }

    public string? Sql { get; private set; }

    public async Task OnGetAsync()
    {
        // Групування студентів за групою. Ключ містить поля пов'язаної сутності, тому EF Core
        // додає INNER JOIN Groups і переносить їх у GROUP BY; агрегати рахує SQL Server.
        var byGroupQuery = _db.Students
            .GroupBy(s => new { s.GroupId, s.Group!.Code, s.Group.Specialty, s.Group.Course })
            // Сортуємо за ключем ДО Select: властивості record, створеного конструктором, EF Core у SQL не перекладає
            .OrderBy(g => g.Key.Course).ThenBy(g => g.Key.Code)
            .Select(g => new GroupStat(
                g.Key.GroupId, g.Key.Code, g.Key.Specialty, g.Key.Course,
                g.Count(),
                g.Count(s => s.IsActive),
                g.Count(s => s.AverageGrade >= 4.5),
                g.Average(s => s.AverageGrade),
                g.Max(s => s.AverageGrade),
                g.Sum(s => s.Scholarship)));

        ByGroup = await byGroupQuery.ToListAsync();

        ByCourse = await _db.Students
            .GroupBy(s => s.Group!.Course)
            .OrderBy(g => g.Key)
            .Select(g => new CourseStat(g.Key, g.Count(), g.Average(s => s.AverageGrade), g.Sum(s => s.Scholarship)))
            .ToListAsync();

        // Середній бал по всіх студентах (не середнє середніх по групах!)
        OverallAvg = await _db.Students.AnyAsync()
            ? await _db.Students.AverageAsync(s => s.AverageGrade)
            : 0;

        EmptyGroups = await _db.Groups
            .Where(g => !g.Students.Any())
            .OrderBy(g => g.Code)
            .Select(g => g.Code)
            .ToListAsync();

        if (_env.IsDevelopment()) Sql = byGroupQuery.ToQueryString();
    }
}
