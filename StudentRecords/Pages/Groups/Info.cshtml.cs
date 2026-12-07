using Microsoft.AspNetCore.Mvc.RazorPages;

namespace StudentRecords.Pages.Groups;

public class InfoModel : PageModel
{
    public string? Name { get; private set; }

    public void OnGet(string? name)
    {
        if (!string.IsNullOrWhiteSpace(name)) Name = name;
    }
}
