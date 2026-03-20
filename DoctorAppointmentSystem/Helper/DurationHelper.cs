public class DurationHelper : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is TimeOnly time)
        {
            if (time < new TimeOnly(9, 0) || time > new TimeOnly(17, 0))
            {
                return new ValidationResult("Appointments must be scheduled between 9:00 AM and 5:00 PM.");
            }
        }
        return ValidationResult.Success;
    }

    
}