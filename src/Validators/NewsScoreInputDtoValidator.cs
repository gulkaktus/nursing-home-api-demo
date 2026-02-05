using FluentValidation;
using NursingHomeApi.Models;

namespace NursingHomeApi.Validators
{
    public class NewsScoreInputDtoValidator : AbstractValidator<NewsScoreInputDto>
    {
        public NewsScoreInputDtoValidator(IValidator<MeasurementDto> measurementValidator)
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
                    MeasurementType.Temp,
                    MeasurementType.Hr,
                    MeasurementType.Rr
                ];

            var types = measurements.Select(x => x.Type);

            return requiredTypes.All(x => types.Contains(x));
        }
    }
}
