using System;
using PsychologyConsultation.Core.Enums;

namespace PsychologyConsultation.Core.Models
{
    public class TimeSlot
    {
        public string IdentificationNumber { get; private set; }

        public Psychologist Psychologist { get; private set; }

        public Specialization Specialization { get; private set; }

        public DateTime StartTime { get; private set; }

        public int DurationMinutes { get; private set; }

        public Consultation ConsultationType { get; private set; }

        public decimal Price { get; private set; }

        public bool Active { get; private set; }

        public DateTime EndTime =>
            StartTime.AddMinutes(DurationMinutes);

        public TimeSlot(
            string identificationNumber,
            Psychologist psychologist,
            Specialization specialization,
            DateTime startTime,
            int durationMinutes,
            Consultation consultationType,
            decimal price,
            bool active = true)
        {
            IdentificationNumber = identificationNumber;
            Psychologist = psychologist;
            Specialization = specialization;
            StartTime = startTime;
            DurationMinutes = durationMinutes;
            ConsultationType = consultationType;
            Price = price;
            Active = active;
        }

        public void Deactivate()
        {
            Active = false;
        }
    }
}