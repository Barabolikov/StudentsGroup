namespace StudentRecords.Models;

// Сховище студентів у пам'яті застосунку (до підключення бази даних у наступних днях).
// Дані живуть, доки працює процес; після перезапуску відновлюються тестові записи.
public static class StudentStore
{
    // Об'єкт синхронізації: сторінки обробляються паралельно в різних потоках
    private static readonly object Sync = new();

    private static readonly List<Student> Students = new()
    {
        new() { Id = 1, LastName = "Бондаренко", FirstName = "Андрій",    Email = "andrii@college.ua", Phone = "+380501112233", BirthDate = new DateTime(2007, 3, 12),  GroupName = "КН-31",  AverageGrade = 4.6, Scholarship = 2000m },
        new() { Id = 2, LastName = "Шевченко",   FirstName = "Олена",     Email = "olena@college.ua",  Phone = "+380672223344", BirthDate = new DateTime(2006, 11, 5),  GroupName = "КН-31",  AverageGrade = 4.9, Scholarship = 2500m },
        new() { Id = 3, LastName = "Коваленко",  FirstName = "Максим",    Email = "maksym@college.ua", Phone = "+380933334455", BirthDate = new DateTime(2007, 7, 21),  GroupName = "КН-31",  AverageGrade = 3.8, Scholarship = 0m },
        new() { Id = 4, LastName = "Мельник",    FirstName = "Ірина",     Email = "iryna@college.ua",  Phone = null,            BirthDate = new DateTime(2007, 1, 30),  GroupName = "КН-32",  AverageGrade = 4.2, Scholarship = 1500m },
        new() { Id = 5, LastName = "Ткаченко",   FirstName = "Дмитро",    Email = "dmytro@college.ua", Phone = "+380975556677", BirthDate = new DateTime(2006, 9, 17),  GroupName = "КН-32",  AverageGrade = 3.1, Scholarship = 0m, IsActive = false },
        new() { Id = 6, LastName = "Кравченко",  FirstName = "Софія",     Email = "sofiia@college.ua", Phone = "+380506667788", BirthDate = new DateTime(2007, 5, 8),   GroupName = "ІПЗ-21", AverageGrade = 4.7, Scholarship = 2000m },
        new() { Id = 7, LastName = "Олійник",    FirstName = "Владислав", Email = "vlad@college.ua",   Phone = "+380637778899", BirthDate = new DateTime(2006, 12, 14), GroupName = "ІПЗ-21", AverageGrade = 4.0, Scholarship = 1500m },
        new() { Id = 8, LastName = "Савченко",   FirstName = "Марія",     Email = "mariia@college.ua", Phone = "+380688889900", BirthDate = new DateTime(2008, 2, 26),  GroupName = "КІ-11",  AverageGrade = 3.6, Scholarship = 0m }
    };

    private static int _nextId = Students.Max(s => s.Id) + 1;

    // Повертає копію списку, відсортовану за прізвищем та ім'ям
    public static List<Student> GetAll()
    {
        lock (Sync)
            return Students.OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ToList();
    }

    public static Student? Find(int id)
    {
        lock (Sync)
            return Students.FirstOrDefault(s => s.Id == id);
    }

    // Додає студента і присвоює йому новий ідентифікатор (значення Id з форми ігнорується)
    public static void Add(Student student)
    {
        lock (Sync)
        {
            student.Id = _nextId++;
            Students.Add(student);
        }
    }

    // Оновлює всі редаговані поля наявного запису; false — запис не знайдено
    public static bool Update(Student student)
    {
        lock (Sync)
        {
            var s = Students.FirstOrDefault(x => x.Id == student.Id);
            if (s == null) return false;
            s.LastName = student.LastName;
            s.FirstName = student.FirstName;
            s.Email = student.Email;
            s.Phone = student.Phone;
            s.BirthDate = student.BirthDate;
            s.GroupName = student.GroupName;
            s.AverageGrade = student.AverageGrade;
            s.Scholarship = student.Scholarship;
            s.IsActive = student.IsActive;
            return true;
        }
    }

    // Перевірка унікальності email (без урахування регістру); exceptId — запис, який редагується
    public static bool EmailExists(string? email, int exceptId = 0)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        lock (Sync)
            return Students.Any(s => s.Id != exceptId &&
                                     s.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    // Перевірка, чи немає вже студента з тими самими прізвищем, ім'ям і датою народження
    public static bool PersonExists(string? lastName, string? firstName, DateTime birthDate, int exceptId = 0)
    {
        lock (Sync)
            return Students.Any(s => s.Id != exceptId &&
                                     string.Equals(s.LastName, lastName?.Trim(), StringComparison.CurrentCultureIgnoreCase) &&
                                     string.Equals(s.FirstName, firstName?.Trim(), StringComparison.CurrentCultureIgnoreCase) &&
                                     s.BirthDate.Date == birthDate.Date);
    }

    // Змінює стан «навчається / відраховано»; повертає новий стан або null, якщо запис не знайдено
    public static bool? ToggleActive(int id)
    {
        lock (Sync)
        {
            var s = Students.FirstOrDefault(x => x.Id == id);
            if (s == null) return null;
            s.IsActive = !s.IsActive;
            return s.IsActive;
        }
    }

    public static bool Remove(int id)
    {
        lock (Sync)
            return Students.RemoveAll(s => s.Id == id) > 0;
    }
}
