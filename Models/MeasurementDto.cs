
public class MeasurementDto(MeasurementType type, int value)
{
    public MeasurementType Type { get; init; } = type;
    public int Value { get; init; } = value;
}

public class NewsScoreInputDto(List<MeasurementDto> measurements)
{
    public List<MeasurementDto> Measurements { get; init; } = measurements;
}


public class NewsScoreDto(int score) // Or something like that
{
    public int Score { get; init; } = score;
}


public enum MeasurementType
{
    TEMP,
    HR,
    RR
}