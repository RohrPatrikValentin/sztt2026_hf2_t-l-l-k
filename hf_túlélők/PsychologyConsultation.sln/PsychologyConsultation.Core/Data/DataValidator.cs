using System;
using System.Linq;
using System.Collections.Generic;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Core.Interfaces;
using PsychologyConsultation.Core.Exceptions;

namespace PsychologyConsultation.Core.Data
{
    public class DataValidator : IDataValidator
    {
        public void Validate(ApplicationData data)
        {
            ValidateIdentifiers(data);
            ValidateSpecializations(data);
            ValidatePsychologists(data);
            ValidateClients(data);
            ValidateTimeSlots(data);
            ValidateBookings(data);
            ValidateWaitingList(data);
        }

        private void ValidateIdentifiers(ApplicationData data)
        {
            ValidateIds(data.Specializations
                .Select(x => x.IdentificationNumber));

            ValidateIds(data.Psychologists
                .Select(x => x.IdentificationNumber));

            ValidateIds(data.Clients
                .Select(x => x.IdentificationNumber));

            ValidateIds(data.TimeSlots
                .Select(x => x.IdentificationNumber));

            ValidateIds(data.Bookings
                .Select(x => x.IdentificationNumber));

            ValidateIds(data.WaitingList
                .Select(x => x.IdentificationNumber));
        }

        private void ValidateIds(IEnumerable<string> ids)
        {
            var uniqueIds = new HashSet<string>();

            foreach (var id in ids)
            {
                if (string.IsNullOrWhiteSpace(id))
                {
                    throw new DataLoadException(
                        "Hiányzó azonosító.");
                }

                if (!uniqueIds.Add(id))
                {
                    throw new DataLoadException(
                        $"Duplikált azonosító: {id}");
                }
            }
        }

        private void ValidateSpecializations(ApplicationData data)
        {
            foreach (var specialization in data.Specializations)
            {
                if (string.IsNullOrWhiteSpace(specialization.Name))
                {
                    throw new DataLoadException(
                        "A szakterület neve nem lehet üres.");
                }
            }
        }

        private void ValidatePsychologists(ApplicationData data)
        {
            foreach (var psychologist in data.Psychologists)
            {
                if (string.IsNullOrWhiteSpace(psychologist.Name) ||
                    string.IsNullOrWhiteSpace(psychologist.Email))
                {
                    throw new DataLoadException(
                        "Hiányos pszichológusadatok.");
                }

                if (!psychologist.Specializations.Any(x => x.Active))
                {
                    throw new DataLoadException(
                        $"Nincs aktív szakterület: {psychologist.Name}");
                }
            }
        }

        private void ValidateClients(ApplicationData data)
        {
            foreach (var client in data.Clients)
            {
                if (string.IsNullOrWhiteSpace(client.Name) ||
                    string.IsNullOrWhiteSpace(client.Email))
                {
                    throw new DataLoadException(
                        "Hiányos kliensadatok.");
                }
            }
        }

        private void ValidateTimeSlots(ApplicationData data)
        {
            foreach (var slot in data.TimeSlots)
            {
                if (slot.DurationMinutes <= 0)
                {
                    throw new DataLoadException(
                        $"Érvénytelen időtartam: {slot.IdentificationNumber}");
                }

                if (slot.Price < 0)
                {
                    throw new DataLoadException(
                        $"Érvénytelen ár: {slot.IdentificationNumber}");
                }

                if (slot.Active &&
                    slot.Psychologist.Active &&
                    slot.Specialization.Active &&
                    !slot.Psychologist.Specializations.Any(
                        x => x.IdentificationNumber ==
                        slot.Specialization.IdentificationNumber))
                {
                    throw new DataLoadException(
                        $"Érvénytelen szakterület: {slot.IdentificationNumber}");
                }
            }

            var groups = data.TimeSlots
                .Where(x => x.Active)
                .GroupBy(x => x.Psychologist.IdentificationNumber);

            foreach (var group in groups)
            {
                var slots = group
                    .OrderBy(x => x.StartTime)
                    .ToList();

                for (int i = 1; i < slots.Count; i++)
                {
                    if (slots[i].StartTime < slots[i - 1].EndTime)
                    {
                        throw new DataLoadException(
                            $"Átfedő idősávok: {group.Key}");
                    }
                }
            }
        }

        private void ValidateBookings(ApplicationData data)
        {
            var duplicateBooking = data.Bookings
                .Where(x => x.Status != BookingStatus.Cancelled)
                .GroupBy(x => x.TimeSlot.IdentificationNumber)
                .Any(x => x.Count() > 1);

            if (duplicateBooking)
            {
                throw new DataLoadException(
                    "Egy idősávhoz több nem lemondott foglalás tartozik.");
            }

            foreach (var booking in data.Bookings)
            {
                if (booking.BookedPrice < 0)
                {
                    throw new DataLoadException(
                        "Érvénytelen foglalási ár.");
                }
            }
        }

        private void ValidateWaitingList(ApplicationData data)
        {
            foreach (var entry in data.WaitingList)
            {
                if (entry.PreferredStartDate >
                    entry.PreferredEndDate)
                {
                    throw new DataLoadException(
                        "Érvénytelen várólista-dátumintervallum.");
                }

                if (entry.Psychologist == null &&
                    entry.Specialization == null)
                {
                    throw new DataLoadException(
                        "A várólistához pszichológus vagy szakterület szükséges.");
                }
            }

            var duplicateEntry = data.WaitingList
                .Where(x => x.Status == WaitingListStatus.Active &&
                            x.Psychologist != null)
                .GroupBy(x => new
                {
                    ClientId = x.Client.IdentificationNumber,
                    PsychologistId =
                        x.Psychologist!.IdentificationNumber
                })
                .Any(x => x.Count() > 1);

            if (duplicateEntry)
            {
                throw new DataLoadException(
                    "Duplikált aktív várólista-bejegyzés.");
            }
        }
    }
}