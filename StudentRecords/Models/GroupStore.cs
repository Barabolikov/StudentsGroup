namespace StudentRecords.Models;

// Довідник груп у пам'яті (джерело для списку вибору у формі студента)
public static class GroupStore
{
    private static readonly List<Group> Groups = new()
    {
        new() { Id = 1, Code = "КН-31",  Specialty = "Комп'ютерні науки",                  Course = 3, Curator = "Петренко О. В." },
        new() { Id = 2, Code = "КН-32",  Specialty = "Комп'ютерні науки",                  Course = 3, Curator = "Іваненко Н. С." },
        new() { Id = 3, Code = "ІПЗ-21", Specialty = "Інженерія програмного забезпечення", Course = 2, Curator = "Сидоренко М. П." },
        new() { Id = 4, Code = "КІ-11",  Specialty = "Комп'ютерна інженерія",              Course = 1, Curator = "Гончаренко Т. А." },
        new() { Id = 5, Code = "КБ-41",  Specialty = "Кібербезпека",                       Course = 4, Curator = "Литвиненко В. І." }
    };

    public static IReadOnlyList<Group> GetAll() => Groups;

    public static Group? FindByCode(string? code) =>
        Groups.FirstOrDefault(g => string.Equals(g.Code, code, StringComparison.OrdinalIgnoreCase));

    public static IEnumerable<string> Codes => Groups.Select(g => g.Code);
}
