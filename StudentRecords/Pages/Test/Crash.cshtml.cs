using Microsoft.AspNetCore.Mvc.RazorPages;

namespace StudentRecords.Pages.Test;

// Тестова сторінка для порівняння обробки винятків у середовищах Development і Production (день 2, рівень 3)
public class CrashModel : PageModel
{
    public void OnGet()
    {
        throw new Exception("Тест");
    }
}
