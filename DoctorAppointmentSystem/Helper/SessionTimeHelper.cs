
public class SessionTimeHelper : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not TimeOnly time)
            return ValidationResult.Success;
        
            if (time.Minute % 30 != 0)
                return new ValidationResult("Appointment time must be in 30-minute intervals.");
        
        return ValidationResult.Success;
    }
}

