using System.Collections.Generic;
using System.Linq;

namespace PsychologyConsultation.Core.Data.DTOs
{
    public class ApplicationDataDto
    {
        public List<SpecializationDto> Specializations { get; set; }
            = new List<SpecializationDto>();

        public List<PsychologistDto> Psychologists { get; set; }
            = new List<PsychologistDto>();

        public List<ClientDto> Clients { get; set; }
            = new List<ClientDto>();

        public List<TimeSlotDto> TimeSlots { get; set; }
            = new List<TimeSlotDto>();

        public List<BookingDto> Bookings { get; set; }
            = new List<BookingDto>();

        public List<WaitingListEntryDto> WaitingList { get; set; }
            = new List<WaitingListEntryDto>();
    }
}