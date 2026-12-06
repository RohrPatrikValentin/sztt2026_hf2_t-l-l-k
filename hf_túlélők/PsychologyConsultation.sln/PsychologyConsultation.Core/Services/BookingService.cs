using System;
using System.Linq;
using System.Collections.Generic;
using PsychologyConsultation.Core.Models;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Core.Interfaces;
using PsychologyConsultation.Core.Exceptions;
using PsychologyConsultation.Core.Repositories;

namespace PsychologyConsultation.Core.Services
{
    public class BookingService : IBookingService
    {
        private readonly RepositoryContext _repositories;
        private readonly SessionService _session;
        private readonly TimeProvider _clock;

        public BookingService(
            RepositoryContext repositories,
            SessionService session,
            TimeProvider? clock = null)
        {
            _repositories = repositories;
            _session = session;
            _clock = clock ?? TimeProvider.System;
        }

        public Booking Book(string slotId)
        {
            _session.RequireRole(Role.Client);

            return CreateBooking(
                _session.CurrentClient!,
                slotId);
        }

        internal Booking CreateBooking(
            Client client,
            string slotId)
        {
            lock (_repositories.SyncRoot)
            {
                var slot = _repositories.TimeSlots.GetById(slotId)
                    ?? throw new BusinessException(
                        "Az idősáv nem található.");

                var now = Now();

                if (!slot.Active)
                {
                    throw new BusinessException(
                        "Az idősáv inaktív.");
                }

                if (!slot.Psychologist.Active)
                {
                    throw new BusinessException(
                        "A pszichológus inaktív.");
                }

                if (!slot.Specialization.Active)
                {
                    throw new BusinessException(
                        "A szakterület inaktív.");
                }

                if (slot.StartTime <= now)
                {
                    throw new BusinessException(
                        "Az idősáv már elkezdődött.");
                }

                bool occupied = _repositories.Bookings.GetAll()
                    .Any(b =>
                        b.TimeSlot.IdentificationNumber == slotId &&
                        b.Status != BookingStatus.Cancelled);

                if (occupied)
                {
                    throw new BusinessException(
                        "Az idősáv már foglalt.");
                }

                var booking = new Booking(
                    Guid.NewGuid().ToString(),
                    client,
                    slot,
                    BookingStatus.Confirmed,
                    now,
                    slot.Price);

                _repositories.Bookings.Add(booking);

                return booking;
            }
        }

        public IReadOnlyList<string> Cancel(string bookingId)
        {
            _session.RequireRole(Role.Client);

            lock (_repositories.SyncRoot)
            {
                var booking = GetRequired(bookingId);

                if (booking.Client.IdentificationNumber !=
                    _session.CurrentClient!.IdentificationNumber)
                {
                    throw new BusinessException(
                        "Csak saját foglalás mondható le.");
                }

                booking.Cancel(Now());

                return ProcessWaitingList(booking.TimeSlot);
            }
        }

        public void Complete(string bookingId)
        {
            _session.RequireRole(Role.Psychologist);

            lock (_repositories.SyncRoot)
            {
                var booking = GetOwnedBooking(bookingId);

                booking.Complete(Now());
            }
        }

        public void MarkAsNoShow(string bookingId)
        {
            _session.RequireRole(Role.Psychologist);

            lock (_repositories.SyncRoot)
            {
                var booking = GetOwnedBooking(bookingId);

                booking.MarkAsNoShow(Now());
            }
        }

        public IReadOnlyList<Booking> GetMyBookings()
        {
            _session.RequireRole(Role.Client);

            lock (_repositories.SyncRoot)
            {
                string clientId =
                    _session.CurrentClient!.IdentificationNumber;

                return _repositories.Bookings.GetAll()
                    .Where(b =>
                        b.Client.IdentificationNumber == clientId)
                    .OrderBy(b => b.TimeSlot.StartTime)
                    .ToList();
            }
        }

        public IReadOnlyList<Booking> GetMyActiveBookings()
        {
            _session.RequireRole(Role.Psychologist);

            lock (_repositories.SyncRoot)
            {
                string psychologistId =
                    _session.CurrentPsychologist!.IdentificationNumber;

                return _repositories.Bookings.GetAll()
                    .Where(b =>
                        b.TimeSlot.Psychologist.IdentificationNumber ==
                            psychologistId &&
                        b.Status == BookingStatus.Confirmed)
                    .OrderBy(b => b.TimeSlot.StartTime)
                    .ToList();
            }
        }

        private Booking GetRequired(string bookingId)
        {
            return _repositories.Bookings.GetById(bookingId)
                ?? throw new BusinessException(
                    "A foglalás nem található.");
        }

        private Booking GetOwnedBooking(string bookingId)
        {
            var booking = GetRequired(bookingId);

            if (booking.TimeSlot.Psychologist.IdentificationNumber !=
                _session.CurrentPsychologist!.IdentificationNumber)
            {
                throw new BusinessException(
                    "Csak saját konzultáció kezelhető.");
            }

            return booking;
        }

        private DateTime Now()
        {
            return _clock.GetLocalNow().DateTime;
        }

        private IReadOnlyList<string> ProcessWaitingList(TimeSlot slot)
        {
            var errors = new List<string>();

            var slotDate = DateOnly.FromDateTime(slot.StartTime);

            var candidates = _repositories.WaitingList.GetAll()
                .Where(w =>
                    w.Status == WaitingListStatus.Active &&

                    slotDate >= w.PreferredStartDate &&
                    slotDate <= w.PreferredEndDate &&

                    (w.Psychologist == null ||
                     w.Psychologist.IdentificationNumber ==
                        slot.Psychologist.IdentificationNumber) &&

                    (w.Specialization == null ||
                     w.Specialization.IdentificationNumber ==
                        slot.Specialization.IdentificationNumber))
                .OrderBy(w => w.CreatedAt)
                .ToList();

            foreach (var candidate in candidates)
            {
                try
                {
                    CreateBooking(
                        candidate.Client,
                        slot.IdentificationNumber);

                    candidate.Fulfill();

                    break;
                }
                catch (BusinessException ex)
                {
                    errors.Add(
                        $"Várólista: {candidate.IdentificationNumber} - "
                        + ex.Message);
                }
            }

            return errors;
        }


        public IReadOnlyList<Booking> GetMyConsultations()
        {
            _session.RequireRole(Role.Psychologist);

            lock (_repositories.SyncRoot)
            {
                string psychologistId =
                    _session.CurrentPsychologist!.IdentificationNumber;

                return _repositories.Bookings.GetAll()
                    .Where(b =>
                        b.TimeSlot.Psychologist.IdentificationNumber
                            == psychologistId)
                    .OrderBy(b => b.TimeSlot.StartTime)
                    .ToList();
            }
        }
    }


}