

    public class DaysHelper : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateOnly date)
            {
                if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Friday)
                {
                    return new ValidationResult("Appointments cannot be scheduled on weekends.");
                }
            }
            return ValidationResult.Success;
        }
    }

