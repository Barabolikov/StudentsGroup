using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace StudentRecords.Validation;

// Власний атрибут: дата не може бути пізнішою за сьогодні.
// Серверна перевірка — метод IsValid; клієнтська — інтерфейс IClientModelValidator,
// який додає до поля атрибути data-val-notinfuture, а правило з такою назвою реєструється
// у wwwroot/js/validation-extensions.js для jQuery Validation.
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public class NotInFutureAttribute : ValidationAttribute, IClientModelValidator
{
    public NotInFutureAttribute() : base("{0} не може бути в майбутньому.") { }

    public override bool IsValid(object? value) => value switch
    {
        null => true,                                   // обов'язковість перевіряє [Required]
        DateTime d => d.Date <= DateTime.Today,
        DateOnly d => d <= DateOnly.FromDateTime(DateTime.Today),
        _ => false
    };

    public void AddValidation(ClientModelValidationContext context)
    {
        MergeAttribute(context.Attributes, "data-val", "true");
        MergeAttribute(context.Attributes, "data-val-notinfuture",
            FormatErrorMessage(context.ModelMetadata.GetDisplayName()));
    }

    private static void MergeAttribute(IDictionary<string, string> attributes, string key, string value)
    {
        attributes.TryAdd(key, value);
    }
}
