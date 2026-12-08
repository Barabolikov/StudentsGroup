using StudentRecords.Models;

namespace StudentRecords.Data;

// Тестові дані: 5 груп і 10 студентів.
// Використовуються двічі: у HasData (міграція) і в DbInitializer (заповнення порожніх таблиць під час запуску).
// Усі значення фіксовані (жодного DateTime.Now): HasData порівнює дані з попереднім знімком моделі,
// і змінне значення породжувало б UpdateData у кожній новій міграції.
public static class SeedData
{
    public static Group[] Groups => new[]
    {
        new Group { Id = 1, Code = "КН-31",  Specialty = "Комп'ютерні науки",                  Course = 3, Curator = "Петренко О. В." },
        new Group { Id = 2, Code = "КН-32",  Specialty = "Комп'ютерні науки",                  Course = 3, Curator = "Іваненко Н. С." },
        new Group { Id = 3, Code = "ІПЗ-21", Specialty = "Інженерія програмного забезпечення", Course = 2, Curator = "Сидоренко М. П." },
        new Group { Id = 4, Code = "КІ-11",  Specialty = "Комп'ютерна інженерія",              Course = 1, Curator = "Гончаренко Т. А." },
        new Group { Id = 5, Code = "КБ-41",  Specialty = "Кібербезпека",                       Course = 4, Curator = "Литвиненко В. І." }
    };

    // Фіксована дата створення тестових записів
    private static readonly DateTime Seeded = new(2026, 9, 1, 8, 0, 0);

    public static Student[] Students => new[]
    {
        new Student { Id = 1,  LastName = "Бондаренко", FirstName = "Андрій",    Email = "andrii@college.ua",  Phone = "+380501112233", BirthDate = new DateTime(2007, 3, 12),  GroupId = 1, AverageGrade = 4.6, Scholarship = 2000m, CreatedAt = Seeded },
        new Student { Id = 2,  LastName = "Шевченко",   FirstName = "Олена",     Email = "olena@college.ua",   Phone = "+380672223344", BirthDate = new DateTime(2006, 11, 5),  GroupId = 1, AverageGrade = 4.9, Scholarship = 2500m, CreatedAt = Seeded },
        new Student { Id = 3,  LastName = "Коваленко",  FirstName = "Максим",    Email = "maksym@college.ua",  Phone = "+380933334455", BirthDate = new DateTime(2007, 7, 21),  GroupId = 1, AverageGrade = 3.8, Scholarship = 0m, CreatedAt = Seeded },
        new Student { Id = 4,  LastName = "Мельник",    FirstName = "Ірина",     Email = "iryna@college.ua",   Phone = null,            BirthDate = new DateTime(2007, 1, 30),  GroupId = 2, AverageGrade = 4.2, Scholarship = 1500m, CreatedAt = Seeded },
        new Student { Id = 5,  LastName = "Ткаченко",   FirstName = "Дмитро",    Email = "dmytro@college.ua",  Phone = "+380975556677", BirthDate = new DateTime(2006, 9, 17),  GroupId = 2, AverageGrade = 3.1, Scholarship = 0m, IsActive = false, CreatedAt = Seeded },
        new Student { Id = 6,  LastName = "Кравченко",  FirstName = "Софія",     Email = "sofiia@college.ua",  Phone = "+380506667788", BirthDate = new DateTime(2007, 5, 8),   GroupId = 3, AverageGrade = 4.7, Scholarship = 2000m, CreatedAt = Seeded },
        new Student { Id = 7,  LastName = "Олійник",    FirstName = "Владислав", Email = "vlad@college.ua",    Phone = "+380637778899", BirthDate = new DateTime(2006, 12, 14), GroupId = 3, AverageGrade = 4.0, Scholarship = 1500m, CreatedAt = Seeded },
        new Student { Id = 8,  LastName = "Савченко",   FirstName = "Марія",     Email = "mariia@college.ua",  Phone = "+380688889900", BirthDate = new DateTime(2008, 2, 26),  GroupId = 4, AverageGrade = 3.6, Scholarship = 0m, CreatedAt = Seeded },
        new Student { Id = 9,  LastName = "Руденко",    FirstName = "Тарас",     Email = "taras@college.ua",   Phone = "+380661234567", BirthDate = new DateTime(2008, 4, 3),   GroupId = 4, AverageGrade = 4.5, Scholarship = 1500m, CreatedAt = Seeded },
        new Student { Id = 10, LastName = "Лисенко",    FirstName = "Катерина",  Email = "kateryna@college.ua", Phone = "+380991239876", BirthDate = new DateTime(2005, 8, 19), GroupId = 5, AverageGrade = 4.3, Scholarship = 1500m, CreatedAt = Seeded }
    };
}
