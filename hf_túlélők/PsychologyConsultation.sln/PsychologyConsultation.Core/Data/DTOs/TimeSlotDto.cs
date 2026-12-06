using PsychologyConsultation.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologyConsultation.Core.Data.DTOs
{
    public class TimeSlotDto
    {
        public string SlotId { get; set; } = string.Empty;
        public string PsychologistId { get; set; } = string.Empty;
        public string SpecializationId { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }

        public int DurationMinutes { get; set; }
        public Consultation Type { get; set; }
        public decimal Price { get; set; }
    }
}
