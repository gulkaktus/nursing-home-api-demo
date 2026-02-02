using FluentValidation;

public class NewsScoreInputValidator : AbstractValidator<NewsScoreInput>
{
    public NewsScoreInputValidator(IValidator<Measurement> measurementValidator)
    {
        RuleFor(x => x)
            .Must(x => x.Measurements.Count == 3 && HasAllRequiredTypes(x.Measurements))
            .WithMessage("NEWS score input must contain one of each type: TEMP, HR and RR");

        RuleForEach(x => x.Measurements)
            .SetValidator(measurementValidator);
                
    }

    private bool HasAllRequiredTypes(List<Measurement> measurements)
    {
        List<MeasurementType> requiredTypes =
            [
                MeasurementType.TEMP, 
                MeasurementType.HR, 
                MeasurementType.RR
            ];

        var types = measurements.Select(x => x.Type);

        return requiredTypes.All(x => types.Contains(x));
    }
}