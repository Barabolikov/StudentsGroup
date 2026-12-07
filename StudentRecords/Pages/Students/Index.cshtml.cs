using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentRecords.Models;

namespace StudentRecords.Pages.Students;

public class IndexModel : PageModel
{
    public List<Student> Students { get; private set; } = new();

    public void OnGet()
    {
        Students = new List<Student>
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
    }
}
