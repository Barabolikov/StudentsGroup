using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace StudentRecords.Pages;

// Дружня сторінка для відповідей з кодами помилок без тіла (404, 400, 405 ...).
// Викликається повторним виконанням конвеєра (UseStatusCodePagesWithReExecute), тому код стану зберігається.
[IgnoreAntiforgeryToken]
public class StatusCodeModel : PageModel
{
    public int Code { get; private set; }

    public string Message { get; private set; } = "";

    public string? OriginalPath { get; private set; }

    public void OnGet(int code) => Fill(code);

    // Повторне виконання зберігає метод початкового запиту, тому потрібен і обробник POST
    public void OnPost(int code) => Fill(code);

    private void Fill(int code)
    {
        Code = code;
        Message = code switch
        {
            404 => "Сторінку не знайдено",
            400 => "Некоректний запит",
            403 => "Доступ заборонено",
            405 => "Метод не підтримується",
            _ => "Сталася помилка"
        };
        var feature = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
        OriginalPath = feature is null ? null : feature.OriginalPath + feature.OriginalQueryString;
    }
}
