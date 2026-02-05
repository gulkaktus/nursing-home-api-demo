namespace NursingHomeApi.Models
{
    public class NewsScoreInput(int temperature, int heartRate, int respiratoryRate)
    {
        public int Temperature { get; } = temperature;
        public int HeartRate { get; } = heartRate;
        public int RespiratoryRate { get; } = respiratoryRate;

        public static NewsScoreInput FromDto(NewsScoreInputDto dto)
        {
            var measurements = dto.Measurements;
            var temp = measurements.Find(m => m.Type == MeasurementType.Temp);
            var hr = measurements.Find(m => m.Type == MeasurementType.Hr);
            var rr = measurements.Find(m => m.Type == MeasurementType.Rr);

            if (temp is null || hr is null || rr is null)
            {
                throw new ArgumentException("Missing measurement type");
            }

            return new NewsScoreInput(temperature: temp.Value, heartRate: hr.Value, respiratoryRate: rr.Value);
        }
        public int GetScore()
        {
            return GetTempScore() + GetHRScore() + GetRRScore();
        }

        private int GetTempScore()
        {
            if (!(Temperature is > TempRange.LowerExclusive and <= TempRange.UpperInclusive))
            {
                throw new ArgumentOutOfRangeException(nameof(Temperature));
            }

            if (Temperature <= 35) return 3;
            if (Temperature <= 36) return 1;
            if (Temperature <= 38) return 0;
            if (Temperature <= 39) return 1;

            return 2;
        }
        private int GetHRScore()
        {
            if (!(HeartRate is > HrRange.LowerExclusive and <= HrRange.UpperInclusive))
            {
                throw new ArgumentOutOfRangeException(nameof(HeartRate));
            }

            if (HeartRate <= 40) return 3;
            if (HeartRate <= 50) return 1;
            if (HeartRate <= 90) return 0;
            if (HeartRate <= 110) return 1;
            if (HeartRate <= 130) return 2;

            return 3;
        }
        private int GetRRScore()
        {
            if (!(RespiratoryRate is > RrRange.LowerExclusive and <= RrRange.UpperInclusive))
            {
                throw new ArgumentOutOfRangeException(nameof(RespiratoryRate));
            }

            if (RespiratoryRate <= 8) return 3;
            if (RespiratoryRate <= 11) return 1;
            if (RespiratoryRate <= 20) return 0;
            if (RespiratoryRate <= 24) return 2;

            return 3;
        }
    }
}