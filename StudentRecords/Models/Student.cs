namespace StudentRecords.Models;

// Основна сутність варіанта — студент академічної групи
public class Student
{
    public int Id { get; set; }

    public string LastName { get; set; } = "";

    public string FirstName { get; set; } = "";

    public string Email { get; set; } = "";

    public string? Phone { get; set; }

    public DateTime BirthDate { get; set; }

    // На цьому етапі пов'язана сутність (група) зберігається як рядок; у день 6 — зовнішній ключ GroupId
    public string GroupName { get; set; } = "";

    public double AverageGrade { get; set; }

    public decimal Scholarship { get; set; }

    public bool IsActive { get; set; } = true;

    // Обчислювані властивості (не зберігаються, лише для відображення)
    public string FullName => $"{LastName} {FirstName}";

    public int Age
    {
        get
        {
            var today = DateTime.Today;
            int age = today.Year - BirthDate.Year;
            if (BirthDate.Date > today.AddYears(-age)) age--;
            return age;
        }
    }

    // Правило умовного виділення: середній бал від 4,5 — «Відмінник»
    public bool IsExcellent => AverageGrade >= 4.5;
}
