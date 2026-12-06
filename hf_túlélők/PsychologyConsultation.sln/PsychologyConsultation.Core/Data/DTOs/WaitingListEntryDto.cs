using System;
using PsychologyConsultation.Core.Enums;

namespace PsychologyConsultation.Core.Data.DTOs
{
    public class WaitingListEntryDto
    {
        public string WaitId { get; set; } = string.Empty;

        public string ClientId { get; set; } = string.Empty;

        public string? PsychologistId { get; set; }

        public string? SpecializationId { get; set; }

        public DateOnly PreferredStartDate { get; set; }

        public DateOnly PreferredEndDate { get; set; }

        public DateTime CreatedAt { get; set; }

        public WaitingListStatus Status { get; set; }
    }
}