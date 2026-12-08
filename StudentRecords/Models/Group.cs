using System.ComponentModel.DataAnnotations;

namespace StudentRecords.Models;

// Довідкова сутність (сторона «один») — академічна група.
// Таблиця Groups; первинний ключ Id (IDENTITY) визначається за угодою іменування.
public class Group
{
    public int Id { get; set; }

    // Шифр групи: унікальний індекс задано у Fluent API (AppDbContext)
    [Display(Name = "Шифр")]
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [StringLength(10, ErrorMessage = "{0} не може бути довшим за {1} символів.")]
    public string Code { get; set; } = "";

    [Display(Name = "Спеціальність")]
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [StringLength(100, ErrorMessage = "{0} не може бути довшою за {1} символів.")]
    public string Specialty { get; set; } = "";

    [Display(Name = "Курс")]
    [Range(1, 4, ErrorMessage = "{0} має бути від {1} до {2}.")]
    public int Course { get; set; }

    [Display(Name = "Куратор")]
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [StringLength(100, ErrorMessage = "{0} не може бути довшим за {1} символів.")]
    public string Curator { get; set; } = "";

    // Колекція на стороні «один»: студенти групи (зв'язок «один до багатьох»)
    public List<Student> Students { get; set; } = new();
}
