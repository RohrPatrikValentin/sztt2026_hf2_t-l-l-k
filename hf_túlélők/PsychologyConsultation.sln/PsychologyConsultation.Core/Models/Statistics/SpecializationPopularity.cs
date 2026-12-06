namespace PsychologyConsultation.Core.Models.Statistics
{
    public class SpecializationPopularity
    {
        public string SpecializationId { get; set; } = string.Empty;

        public string SpecializationName { get; set; } = string.Empty;

        public int BookingCount { get; set; }
    }
}