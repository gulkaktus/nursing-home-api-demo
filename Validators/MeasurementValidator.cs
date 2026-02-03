using FluentValidation;

public class MeasurementValidator 
    : AbstractValidator<MeasurementDto>
{
    public MeasurementValidator()
    {
        RuleFor(x => x.Value)
            .GreaterThan(TempRange.LowerExclusive)
            .LessThanOrEqualTo(TempRange.UpperInclusive)
            .When(x => x.Type == MeasurementType.TEMP)
            .Configure(rule => rule.MessageBuilder = _ => $"Temperature must be greater than {TempRange.LowerExclusive} and less than or equal to {TempRange.UpperInclusive}");
        
        RuleFor(x => x.Value)
            .GreaterThan(HrRange.LowerExclusive)
            .LessThanOrEqualTo(HrRange.UpperInclusive)
            .When(x => x.Type == MeasurementType.HR)
            .Configure(rule => rule.MessageBuilder = _ => $"Heart rate must be greater than {HrRange.LowerExclusive} and less than or equal to {HrRange.UpperInclusive}");

        RuleFor(x => x.Value)
            .GreaterThan(RrRange.LowerExclusive)
            .LessThanOrEqualTo(RrRange.UpperInclusive)
            .When(x => x.Type == MeasurementType.RR)
            .Configure(rule => rule.MessageBuilder = _ => $"Respiratory rate must be greater than {RrRange.LowerExclusive} and less than or equal to {RrRange.UpperInclusive}");
    }
}