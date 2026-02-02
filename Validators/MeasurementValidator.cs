using FluentValidation;

public class MeasurementValidator 
    : AbstractValidator<Measurement>
{
    public MeasurementValidator()
    {
        RuleFor(x => x.Value)
            .GreaterThan(TempRange.LowerExclusive)
            .LessThanOrEqualTo(TempRange.UpperInclusive)
            .When(x => x.Type == MeasurementType.TEMP)
            .WithMessage($"Temperature must be greater than {31} and less than or equal to {42}"); // Use constants for upper/lower bounds
        
        RuleFor(x => x.Value)
            .GreaterThan(HrRange.LowerExclusive)
            .LessThanOrEqualTo(HrRange.UpperInclusive)
            .When(x => x.Type == MeasurementType.HR)
            .WithMessage($"Heart rate must be greater than {25} and less than or equal to {200}");

        RuleFor(x => x.Value)
            .GreaterThan(RrRange.LowerExclusive)
            .LessThanOrEqualTo(RrRange.UpperInclusive)
            .When(x => x.Type == MeasurementType.RR)
            .WithMessage($"Respiratory rate must be greater than {3} and less than or equal to {60}");
    }
}