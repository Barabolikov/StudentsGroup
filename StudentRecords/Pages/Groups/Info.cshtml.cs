using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentRecords.Models;

namespace StudentRecords.Pages.Groups;

public class InfoModel : PageModel
{
    public string? Name { get; private set; }

    public Group? Group { get; private set; }

    public List<Student> Students { get; private set; } = new();

    public void OnGet(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return;
        Name = name;
        Group = GroupStore.FindByCode(name);
        Students = StudentStore.GetAll()
            .Where(s => string.Equals(s.GroupName, name, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
