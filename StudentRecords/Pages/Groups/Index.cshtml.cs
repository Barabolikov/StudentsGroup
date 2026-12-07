using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentRecords.Models;

namespace StudentRecords.Pages.Groups;

public class IndexModel : PageModel
{
    public IReadOnlyList<Group> Groups { get; private set; } = Array.Empty<Group>();

    // Кількість студентів у кожній групі (ключ — шифр групи)
    public Dictionary<string, int> StudentCounts { get; private set; } = new();

    public void OnGet()
    {
        Groups = GroupStore.GetAll();
        StudentCounts = StudentStore.GetAll()
            .GroupBy(s => s.GroupName)
            .ToDictionary(g => g.Key, g => g.Count());
    }
}
