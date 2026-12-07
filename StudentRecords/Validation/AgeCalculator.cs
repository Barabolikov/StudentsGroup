namespace StudentRecords.Validation;

public static class AgeCalculator
{
    // Кількість повних років на дату onDate
    public static int FullYears(DateTime birthDate, DateTime onDate)
    {
        int age = onDate.Year - birthDate.Year;
        if (birthDate.Date > onDate.Date.AddYears(-age)) age--;
        return age;
    }
}
