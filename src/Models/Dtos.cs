
namespace NursingHomeApi.Models
{
    public record MeasurementDto(MeasurementType Type, int Value);
    public record NewsScoreInputDto(List<MeasurementDto> Measurements);

    public record NewsScoreDto(int Score);

    public enum MeasurementType
    {
        Temp,
        Hr,
        Rr
    }
}