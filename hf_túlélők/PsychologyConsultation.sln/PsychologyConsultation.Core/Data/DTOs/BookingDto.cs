using PsychologyConsultation.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologyConsultation.Core.Data.DTOs
{
    public class BookingDto
    {
        public string BookingId { get; set; } = string.Empty;
        public string SlotId { get; set; } = string.Empty;
        public string ClientId { get; set; } = string.Empty;
        public DateTime BookedAt { get; set; }
        public decimal BookedPrice { get; set; }
        public BookingStatus Status { get; set; }
        public DateTime? CancelledAt { get; set; }
        public bool? CancelledWithinFreeWindow { get; set; }

    }
}
