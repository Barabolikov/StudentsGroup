using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentRecords.Models;

namespace StudentRecords.Pages.Groups;

public class IndexModel : PageModel
{
    public List<Group> Groups { get; private set; } = new();

    public void OnGet()
    {
        Groups = new List<Group>
        {
            new() { Id = 1, Code = "КН-31",  Specialty = "Комп'ютерні науки",                    Course = 3, Curator = "Петренко О. В." },
            new() { Id = 2, Code = "КН-32",  Specialty = "Комп'ютерні науки",                    Course = 3, Curator = "Іваненко Н. С." },
            new() { Id = 3, Code = "ІПЗ-21", Specialty = "Інженерія програмного забезпечення",   Course = 2, Curator = "Сидоренко М. П." },
            new() { Id = 4, Code = "КІ-11",  Specialty = "Комп'ютерна інженерія",                Course = 1, Curator = "Гончаренко Т. А." },
            new() { Id = 5, Code = "КБ-41",  Specialty = "Кібербезпека",                         Course = 4, Curator = "Литвиненко В. І." }
        };
    }
}
