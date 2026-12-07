using Microsoft.AspNetCore.Mvc.RazorPages;

namespace StudentRecords.Pages.Students;

public class YearModel : PageModel
{
    public int Year { get; private set; }

    public void OnGet(int year)
    {
        Year = year;
    }
}
