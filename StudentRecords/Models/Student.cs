using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using StudentRecords.Validation;

namespace StudentRecords.Models;

// Основна сутність варіанта — студент академічної групи.
// Правила перевірки описано атрибутами Data Annotations; повідомлення українською із заповнювачами:
// {0} — назва поля з [Display], {1}, {2} — параметри атрибута (максимум/мінімум або межі діапазону).
public class Student : IValidatableObject
{
    public int Id { get; set; }

    [Display(Name = "Прізвище")]
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "{0} має містити від {2} до {1} символів.")]
    [RegularExpression(@"^[А-ЩЬЮЯҐЄІЇа-щьюяґєії'’\- ]+$", ErrorMessage = "{0} може містити лише українські літери, апостроф, дефіс і пробіл.")]
    public string LastName { get; set; } = "";

    [Display(Name = "Ім'я")]
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "{0} має містити від {2} до {1} символів.")]
    [RegularExpression(@"^[А-ЩЬЮЯҐЄІЇа-щьюяґєії'’\- ]+$", ErrorMessage = "{0} може містити лише українські літери, апостроф, дефіс і пробіл.")]
    public string FirstName { get; set; } = "";

    [Display(Name = "Email")]
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [EmailAddress(ErrorMessage = "Некоректна адреса електронної пошти.")]
    [StringLength(100, ErrorMessage = "{0} не може бути довшим за {1} символів.")]
    public string Email { get; set; } = "";

    // Необов'язкове поле — тип string?
    [Display(Name = "Телефон")]
    [DataType(DataType.PhoneNumber)]
    [RegularExpression(@"^\+380\d{9}$", ErrorMessage = "{0} вводиться у форматі +380XXXXXXXXX.")]
    public string? Phone { get; set; }

    [Display(Name = "Дата народження")]
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [DataType(DataType.Date)]
    // Формат для відображення (DisplayFor); у полі вводу type="date" браузер показує дату сам
    [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}")]
    [NotInFuture(ErrorMessage = "{0} не може бути в майбутньому.")]
    [AgeRange(15, 60, ErrorMessage = "Вік студента має бути від {1} до {2} років.")]
    public DateTime BirthDate { get; set; }

    // Зовнішній ключ на таблицю Groups: EF Core розпізнає його за угодою «<навігація>Id».
    // Тип int (не int?) — зв'язок обов'язковий: студент завжди належить до групи.
    [Display(Name = "Група")]
    [Range(1, int.MaxValue, ErrorMessage = "Оберіть групу.")]
    public int GroupId { get; set; }

    // Навігаційна властивість: заповнюється лише під час Include або проєкції.
    // Оголошена як Group? — без Include вона дорівнює null; [ValidateNever] — форма її не надсилає.
    [ValidateNever]
    public Group? Group { get; set; }

    [Display(Name = "Середній бал")]
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [Range(1.0, 5.0, ErrorMessage = "{0} має бути від {1} до {2}.")]
    [DisplayFormat(DataFormatString = "{0:F1}")]
    public double AverageGrade { get; set; }

    [Display(Name = "Стипендія, грн")]
    [Required(ErrorMessage = "Поле «{0}» обов'язкове (0 — якщо стипендію не призначено).")]
    [Range(typeof(decimal), "0", "10000", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "{0}: значення від {1} до {2}.")]
    [DataType(DataType.Currency)]
    [DisplayFormat(DataFormatString = "{0:N2} грн")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Scholarship { get; set; }

    [Display(Name = "Навчається")]
    public bool IsActive { get; set; } = true;

    // Дата і час додавання запису (друга міграція AddStudentCreatedAt).
    // У форму не виводиться; значення задає сторінка Create, для наявних рядків — DEFAULT GETDATE()
    [Display(Name = "Додано")]
    [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy HH:mm}")]
    public DateTime CreatedAt { get; set; }

    // Маркер паралельності (оптимістичне блокування, міграція AddRowVersion).
    // У таблиці — стовпець rowversion: SQL Server змінює його значення під час кожного UPDATE.
    // EF Core додає RowVersion в умову WHERE команд UPDATE і DELETE; якщо запис уже змінив
    // інший користувач, не оновиться жоден рядок → DbUpdateConcurrencyException.
    [Timestamp]
    public byte[]? RowVersion { get; set; }

    // Обчислювані властивості (не зберігаються, лише для відображення)
    public string FullName => $"{LastName} {FirstName}";

    public int Age => AgeCalculator.FullYears(BirthDate, DateTime.Today);

    // Правило умовного виділення: середній бал від 4,5 — «Відмінник»
    public bool IsExcellent => AverageGrade >= 4.5;

    // Перехресна перевірка кількох полів (IValidatableObject):
    // стипендію можна призначити лише студенту, який навчається і має середній бал не нижче 4,0.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Scholarship > 0 && AverageGrade < 4.0)
            yield return new ValidationResult(
                "Стипендія призначається лише за середнього балу від 4.0.",
                new[] { nameof(Scholarship) });

        if (Scholarship > 0 && !IsActive)
            yield return new ValidationResult(
                "Відрахованому студенту стипендія не призначається.",
                new[] { nameof(Scholarship) });
    }
}
