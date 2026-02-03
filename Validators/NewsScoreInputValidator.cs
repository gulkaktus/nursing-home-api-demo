using FluentValidation;

public class NewsScoreInputValidator : AbstractValidator<NewsScoreInputDto>
{
    public NewsScoreInputValidator(IValidator<MeasurementDto> measurementValidator)
    {
        RuleFor(x => x)
            .Must(x => x.Measurements.Count == 3 && HasAllRequiredTypes(x.Measurements))
            .WithMessage("NEWS score input must contain exactly one measurement of each type: TEMP, HR and RR");

        RuleForEach(x => x.Measurements)
            .SetValidator(measurementValidator);
                
    }

    private bool HasAllRequiredTypes(List<MeasurementDto> measurements)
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