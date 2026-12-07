using Microsoft.AspNetCore.Mvc;
using StudentRecords.Models;

namespace StudentRecords.Pages.Students;

public class EditModel : StudentFormModel
{
    public override bool ShowActiveSwitch => true;

    public IActionResult OnGet(int id)
    {
        var s = StudentStore.Find(id);
        if (s == null) return NotFound();
        // Копія, щоб незбережені зміни не потрапили в сховище
        Student = new Student
        {
            Id = s.Id, LastName = s.LastName, FirstName = s.FirstName, Email = s.Email, Phone = s.Phone,
            BirthDate = s.BirthDate, GroupName = s.GroupName, AverageGrade = s.AverageGrade,
            Scholarship = s.Scholarship, IsActive = s.IsActive
        };
        return Page();
    }

    public IActionResult OnPost(int id)
    {
        if (StudentStore.Find(id) == null) return NotFound();
        // Ідентифікатор беремо з маршруту, а не з тіла форми
        Student.Id = id;

        if (!ModelState.IsValid) return Page();

        Normalize();
        ValidateBusinessRules(exceptId: id);
        if (!ModelState.IsValid) return Page();

        StudentStore.Update(Student);
        TempData["Message"] = $"Зміни для {Student.LastName} {Student.FirstName} збережено.";
        return RedirectToPage("Details", new { id });
    }
}
