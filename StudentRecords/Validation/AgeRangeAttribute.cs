using System.ComponentModel.DataAnnotations;

namespace StudentRecords.Validation;

// Власний атрибут: вік (повних років на сьогодні) має бути в межах [Min; Max].
// Перевіряється ЛИШЕ на сервері: атрибут не реалізує IClientModelValidator,
// тому тег-хелпер не генерує для нього атрибутів data-val-*, і jQuery Validation про нього не знає.
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public class AgeRangeAttribute : ValidationAttribute
{
    public int Min { get; }
    public int Max { get; }

    public AgeRangeAttribute(int min, int max) : base("Вік має бути від {1} до {2} років.")
    {
        Min = min;
        Max = max;
    }

    public override string FormatErrorMessage(string name) =>
        string.Format(ErrorMessageString, name, Min, Max);

    public override bool IsValid(object? value)
    {
        if (value is not DateTime birthDate) return true;   // обов'язковість перевіряє [Required]
        int age = AgeCalculator.FullYears(birthDate, DateTime.Today);
        return age >= Min && age <= Max;
    }
}
