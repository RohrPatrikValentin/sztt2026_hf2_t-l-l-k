namespace PsychologyConsultation.Core.Models.Statistics
{
    public class PsychologistUtilization
    {
        public string PsychologistId { get; set; } = string.Empty;

        public string PsychologistName { get; set; } = string.Empty;

        public long TotalMinutes { get; set; }

        public long BookedMinutes { get; set; }

        public double? UtilizationPercentage =>
            TotalMinutes == 0
                ? null
                : BookedMinutes * 100.0 / TotalMinutes;
    }
}