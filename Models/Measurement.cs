
public class Measurement
{
    public MeasurementType Type { get; init; }
    public int Value { get; init; }

    public int GetScore( )
    {
        return Type switch
        {
            MeasurementType.TEMP => GetTempScore(),
            MeasurementType.HR => GetHRScore(),
            MeasurementType.RR => GetRRScore(),
            _ => throw new ArgumentOutOfRangeException(nameof(Type)),
        };
    }
    private int GetTempScore()
    {
        if (!(Value is > TempRange.LowerExclusive and <= TempRange.UpperInclusive))
        {
            throw new ArgumentOutOfRangeException(nameof(Value));
        }

        if (Value <= 35) return 3;
        if (Value <= 36) return 1;
        if (Value <= 38) return 0;
        if (Value <= 39) return 1;
        
        return 2;
    }
    private int GetHRScore()
    {
        if (!(Value is > HrRange.LowerExclusive and <= HrRange.UpperInclusive))
        {
            throw new ArgumentOutOfRangeException(nameof(Value));
        }

        if (Value <= 40) return 3;
        if (Value <= 50) return 1;
        if (Value <= 90) return 0;
        if (Value <= 110) return 1;
        if (Value <= 130) return 2;
        
        return 3;
    }
    private int GetRRScore()
    {
        if (!(Value is > RrRange.LowerExclusive and <= RrRange.UpperInclusive))
        {
            throw new ArgumentOutOfRangeException(nameof(Value));
        }

        if (Value <= 8) return 3;
        if (Value <= 11) return 1;
        if (Value <= 20) return 0;
        if (Value <= 24) return 2;
        
        return 3;
    }
}

public class NewsScoreInput
{

    public NewsScoreInput(List<Measurement> measurements)
    {
        Measurements = measurements;
    }
    public List<Measurement> Measurements { get; init; }
    public int CalculateScore()
    {
        return Measurements.Sum(x => x.GetScore()); 
    }
}


public class GetNewsResponse() // Or something like that
{
    public int Score { get; init; }
}


public enum MeasurementType
{
    TEMP,
    HR,
    RR
}