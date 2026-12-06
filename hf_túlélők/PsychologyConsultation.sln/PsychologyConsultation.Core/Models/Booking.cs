using System;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Core.Exceptions;

namespace PsychologyConsultation.Core.Models
{
    public class Booking
    {
        public string IdentificationNumber { get; private set; }

        public Client Client { get; private set; }

        public TimeSlot TimeSlot { get; private set; }

        public BookingStatus Status { get; private set; }

        public DateTime BookingDate { get; private set; }

        public decimal BookedPrice { get; private set; }

        public DateTime? CancelledAt { get; private set; }

        public bool? CancelWithinFreeWindow { get; private set; }

        public Booking(
            string identificationNumber,
            Client client,
            TimeSlot timeSlot,
            BookingStatus status,
            DateTime bookingDate,
            decimal? bookedPrice = null,
            DateTime? cancelledAt = null,
            bool? cancelWithinFreeWindow = null)
        {
            IdentificationNumber = identificationNumber;
            Client = client;
            TimeSlot = timeSlot;
            Status = status;
            BookingDate = bookingDate;
            BookedPrice = bookedPrice ?? timeSlot.Price;
            CancelledAt = cancelledAt;
            CancelWithinFreeWindow = cancelWithinFreeWindow;
        }

        public void Cancel(DateTime cancelledAt)
        {
            EnsureConfirmed();

            if (TimeSlot.StartTime - cancelledAt
                < TimeSpan.FromHours(24))
            {
                throw new BusinessException(
                    "A foglalás már nem mondható le.");
            }

            Status = BookingStatus.Cancelled;
            CancelledAt = cancelledAt;
            CancelWithinFreeWindow = true;
        }

        public void Complete(DateTime now)
        {
            EnsureConfirmed();
            EnsureConsultationEnded(now);

            Status = BookingStatus.Completed;
        }

        public void MarkAsNoShow(DateTime now)
        {
            EnsureConfirmed();
            EnsureConsultationEnded(now);

            Status = BookingStatus.NoShow;
        }

        private void EnsureConfirmed()
        {
            if (Status != BookingStatus.Confirmed)
            {
                throw new BusinessException(
                    "A foglalás állapota már nem módosítható.");
            }
        }

        private void EnsureConsultationEnded(DateTime now)
        {
            if (now < TimeSlot.EndTime)
            {
                throw new BusinessException(
                    "A konzultáció még nem ért véget.");
            }
        }
    }
}