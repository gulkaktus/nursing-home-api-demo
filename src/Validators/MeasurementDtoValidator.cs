using FluentValidation;
using NursingHomeApi.Models;

namespace NursingHomeApi.Validators
{
    public class MeasurementDtoValidator
    : AbstractValidator<MeasurementDto>
    {
        public MeasurementDtoValidator()
        {
            RuleFor(x => x.Value)
                .GreaterThan(TempRange.LowerExclusive)
                .LessThanOrEqualTo(TempRange.UpperInclusive)
                .When(x => x.Type == MeasurementType.Temp)
                .Configure(rule => rule.MessageBuilder = _ => $"Temperature must be greater than {TempRange.LowerExclusive} and less than or equal to {TempRange.UpperInclusive}");

            RuleFor(x => x.Value)
                .GreaterThan(HrRange.LowerExclusive)
                .LessThanOrEqualTo(HrRange.UpperInclusive)
                .When(x => x.Type == MeasurementType.Hr)
                .Configure(rule => rule.MessageBuilder = _ => $"Heart rate must be greater than {HrRange.LowerExclusive} and less than or equal to {HrRange.UpperInclusive}");

            RuleFor(x => x.Value)
                .GreaterThan(RrRange.LowerExclusive)
                .LessThanOrEqualTo(RrRange.UpperInclusive)
                .When(x => x.Type == MeasurementType.Rr)
                .Configure(rule => rule.MessageBuilder = _ => $"Respiratory rate must be greater than {RrRange.LowerExclusive} and less than or equal to {RrRange.UpperInclusive}");
        }
    }
}