using System;
using System.Linq;
using System.Collections.Generic;
using PsychologyConsultation.Core.Models.Statistics;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Core.Interfaces;
using PsychologyConsultation.Core.Exceptions;
using PsychologyConsultation.Core.Repositories;

namespace PsychologyConsultation.Core.Services
{
    public class StatisticsService : IStatisticsService
    {
        private readonly RepositoryContext _repositories;
        private readonly SessionService _session;

        public StatisticsService(
            RepositoryContext repositories,
            SessionService session)
        {
            _repositories = repositories;
            _session = session;
        }

        public IReadOnlyList<PsychologistUtilization> GetUtilization(
            DateOnly startDate,
            DateOnly endDate)
        {
            _session.RequireRole(Role.Admin);

            ValidateDateRange(startDate, endDate);

            lock (_repositories.SyncRoot)
            {
                var slots = _repositories.TimeSlots.GetAll()
                    .Where(s => IsInRange(
                        s.StartTime,
                        startDate,
                        endDate))
                    .ToList();

                var bookedSlotIds = _repositories.Bookings
                    .GetAll()
                    .Where(b =>
                        b.Status != BookingStatus.Cancelled)
                    .Select(b =>
                        b.TimeSlot.IdentificationNumber)
                    .ToHashSet();

                var slotsByPsychologist = slots.ToLookup(
                    s => s.Psychologist.IdentificationNumber);

                var result = new List<PsychologistUtilization>();

                foreach (var psychologist in
                    _repositories.Psychologists.GetAll())
                {
                    var psychologistSlots =
                        slotsByPsychologist[
                            psychologist.IdentificationNumber];

                    long totalMinutes = psychologistSlots
                        .Sum(s => (long)s.DurationMinutes);

                    long bookedMinutes = psychologistSlots
                        .Where(s => bookedSlotIds.Contains(
                            s.IdentificationNumber))
                        .Sum(s => (long)s.DurationMinutes);

                    result.Add(new PsychologistUtilization
                    {
                        PsychologistId =
                            psychologist.IdentificationNumber,

                        PsychologistName = psychologist.Name,

                        TotalMinutes = totalMinutes,

                        BookedMinutes = bookedMinutes
                    });
                }

                return result
                    .OrderByDescending(
                        r => r.UtilizationPercentage)
                    .ToList();
            }
        }

        public IReadOnlyList<SpecializationPopularity> GetPopularity(
            DateOnly startDate,
            DateOnly endDate)
        {
            _session.RequireRole(Role.Admin);

            ValidateDateRange(startDate, endDate);

            lock (_repositories.SyncRoot)
            {
                var bookingCounts = _repositories.Bookings
                    .GetAll()
                    .Where(b => IsInRange(
                        b.TimeSlot.StartTime,
                        startDate,
                        endDate))
                    .GroupBy(b =>
                        b.TimeSlot.Specialization.IdentificationNumber)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Count());

                return _repositories.Specializations
                    .GetAll()
                    .Select(s => new SpecializationPopularity
                    {
                        SpecializationId =
                            s.IdentificationNumber,

                        SpecializationName = s.Name,

                        BookingCount = bookingCounts.TryGetValue(
                            s.IdentificationNumber,
                            out int count)
                                ? count
                                : 0
                    })
                    .OrderByDescending(s => s.BookingCount)
                    .ThenBy(s => s.SpecializationName)
                    .ToList();
            }
        }

        private static bool IsInRange(
            DateTime dateTime,
            DateOnly startDate,
            DateOnly endDate)
        {
            var date = DateOnly.FromDateTime(dateTime);

            return date >= startDate && date <= endDate;
        }

        private static void ValidateDateRange(
            DateOnly startDate,
            DateOnly endDate)
        {
            if (startDate > endDate)
            {
                throw new BusinessException(
                    "Érvénytelen dátumintervallum.");
            }
        }
    }
}