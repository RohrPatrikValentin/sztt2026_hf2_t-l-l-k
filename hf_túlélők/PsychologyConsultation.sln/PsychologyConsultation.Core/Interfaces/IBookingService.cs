using System.Collections.Generic;
using PsychologyConsultation.Core.Models;

namespace PsychologyConsultation.Core.Interfaces
{
    public interface IBookingService
    {
        Booking Book(string slotId);

        IReadOnlyList<string> Cancel(string bookingId);

        void Complete(string bookingId);

        void MarkAsNoShow(string bookingId);

        IReadOnlyList<Booking> GetMyBookings();

        IReadOnlyList<Booking> GetMyActiveBookings();

        IReadOnlyList<Booking> GetMyConsultations();
    }
}