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
    public class TimeSlotService : ITimeSlotService
    {
        private readonly RepositoryContext _repositories;
        private readonly SessionService _session;
        private readonly TimeProvider _clock;

        public TimeSlotService(
            RepositoryContext repositories,
            SessionService session,
            TimeProvider? clock = null)
        {
            _repositories = repositories;
            _session = session;
            _clock = clock ?? TimeProvider.System;
        }

        public TimeSlot Create(
            string specializationId,
            DateTime startTime,
            int durationMinutes,
            Consultation consultationType,
            decimal price)
        {
            _session.RequireRole(Role.Psychologist);

            lock (_repositories.SyncRoot)
            {
                var psychologist = _session.CurrentPsychologist!;

                if (!psychologist.Active)
                {
                    throw new BusinessException(
                        "A pszichológus inaktív.");
                }

                var specialization = _repositories.Specializations
                    .GetById(specializationId)
                    ?? throw new BusinessException(
                        "A szakterület nem található.");

                if (!specialization.Active)
                {
                    throw new BusinessException(
                        "A szakterület inaktív.");
                }

                bool assigned = psychologist.Specializations
                    .Any(s =>
                        s.IdentificationNumber == specializationId);

                if (!assigned)
                {
                    throw new BusinessException(
                        "A szakterület nincs hozzárendelve "
                        + "a pszichológushoz.");
                }

                if (startTime < Now())
                {
                    throw new BusinessException(
                        "Múltbeli idősáv nem hozható létre.");
                }

                if (durationMinutes <= 0)
                {
                    throw new BusinessException(
                        "Az időtartamnak pozitívnak kell lennie.");
                }

                if (price < 0)
                {
                    throw new BusinessException(
                        "Az ár nem lehet negatív.");
                }

                if (!Enum.IsDefined(consultationType))
                {
                    throw new BusinessException(
                        "Érvénytelen konzultációs típus.");
                }

                DateTime endTime =
                    startTime.AddMinutes(durationMinutes);

                bool overlaps = _repositories.TimeSlots.GetAll()
                    .Any(slot =>
                        slot.Active &&
                        slot.Psychologist.IdentificationNumber ==
                            psychologist.IdentificationNumber &&
                        startTime < slot.EndTime &&
                        endTime > slot.StartTime);

                if (overlaps)
                {
                    throw new BusinessException(
                        "Az idősáv átfedésben van "
                        + "egy meglévő idősávval.");
                }

                var timeSlot = new TimeSlot(
                    Guid.NewGuid().ToString(),
                    psychologist,
                    specialization,
                    startTime,
                    durationMinutes,
                    consultationType,
                    price);

                _repositories.TimeSlots.Add(timeSlot);

                return timeSlot;
            }
        }

        public void Deactivate(string slotId)
        {
            _session.RequireRole(Role.Psychologist);

            lock (_repositories.SyncRoot)
            {
                var slot = _repositories.TimeSlots.GetById(slotId)
                    ?? throw new BusinessException(
                        "Az idősáv nem található.");

                if (slot.Psychologist.IdentificationNumber !=
                    _session.CurrentPsychologist!.IdentificationNumber)
                {
                    throw new BusinessException(
                        "Csak saját idősáv inaktiválható.");
                }

                slot.Deactivate();
            }
        }

        public IReadOnlyList<TimeSlot> GetMyTimeSlots()
        {
            _session.RequireRole(Role.Psychologist);

            lock (_repositories.SyncRoot)
            {
                string psychologistId =
                    _session.CurrentPsychologist!.IdentificationNumber;

                return _repositories.TimeSlots.GetAll()
                    .Where(s =>
                        s.Psychologist.IdentificationNumber ==
                        psychologistId)
                    .OrderBy(s => s.StartTime)
                    .ToList();
            }
        }

        public IReadOnlyList<TimeSlot> SearchAvailable(
            string? specializationId = null,
            string? psychologistId = null,
            DateOnly? date = null)
        {
            _session.RequireRole(Role.Client);

            lock (_repositories.SyncRoot)
            {
                var now = Now();

                var occupiedSlotIds = _repositories.Bookings
                    .GetAll()
                    .Where(b => b.Status != BookingStatus.Cancelled)
                    .Select(b => b.TimeSlot.IdentificationNumber)
                    .ToHashSet();

                return _repositories.TimeSlots.GetAll()
                    .Where(s =>
                        s.Active &&
                        s.Psychologist.Active &&
                        s.Specialization.Active &&
                        s.StartTime > now &&
                        !occupiedSlotIds.Contains(
                            s.IdentificationNumber) &&

                        (specializationId == null ||
                         s.Specialization.IdentificationNumber ==
                         specializationId) &&

                        (psychologistId == null ||
                         s.Psychologist.IdentificationNumber ==
                         psychologistId) &&

                        (date == null ||
                         DateOnly.FromDateTime(s.StartTime) == date))
                    .OrderBy(s => s.StartTime)
                    .ToList();
            }
        }

        private DateTime Now()
        {
            return _clock.GetLocalNow().DateTime;
        }
    }
}