using System.Collections.Generic;
using PsychologyConsultation.Core.Models;

namespace PsychologyConsultation.Core.Data
{
    public class ApplicationData
    {
        public List<Specialization> Specializations { get; set; }
            = new List<Specialization>();

        public List<Psychologist> Psychologists { get; set; }
            = new List<Psychologist>();

        public List<Client> Clients { get; set; }
            = new List<Client>();

        public List<TimeSlot> TimeSlots { get; set; }
            = new List<TimeSlot>();

        public List<Booking> Bookings { get; set; }
            = new List<Booking>();

        public List<WaitingListEntry> WaitingList { get; set; }
            = new List<WaitingListEntry>();
    }
}