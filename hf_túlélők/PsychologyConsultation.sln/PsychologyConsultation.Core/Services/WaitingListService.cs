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
    public class WaitingListService : IWaitingListService
    {
        private readonly RepositoryContext _repositories;
        private readonly SessionService _session;
        private readonly TimeProvider _clock;

        public WaitingListService(
            RepositoryContext repositories,
            SessionService session,
            TimeProvider? clock = null)
        {
            _repositories = repositories;
            _session = session;
            _clock = clock ?? TimeProvider.System;
        }

        public WaitingListEntry Join(
            string? psychologistId,
            string? specializationId,
            DateOnly preferredStartDate,
            DateOnly preferredEndDate)
        {
            _session.RequireRole(Role.Client);

            lock (_repositories.SyncRoot)
            {
                var client = _session.CurrentClient!;

                psychologistId = string.IsNullOrWhiteSpace(psychologistId)
                    ? null : psychologistId;

                specializationId = string.IsNullOrWhiteSpace(specializationId)
                    ? null : specializationId;

                if (psychologistId == null &&
                    specializationId == null)
                {
                    throw new BusinessException(
                        "Pszichológust vagy szakterületet "
                        + "kötelező választani.");
                }

                if (preferredStartDate > preferredEndDate)
                {
                    throw new BusinessException(
                        "Érvénytelen dátumintervallum.");
                }

                var now = _clock.GetLocalNow().DateTime;

                if (preferredEndDate < DateOnly.FromDateTime(now))
                {
                    throw new BusinessException(
                        "A dátumintervallum már lejárt.");
                }

                Psychologist? psychologist = null;
                Specialization? specialization = null;

                if (psychologistId != null)
                {
                    psychologist = _repositories.Psychologists
                        .GetById(psychologistId)
                        ?? throw new BusinessException(
                            "A pszichológus nem található.");

                    if (!psychologist.Active)
                    {
                        throw new BusinessException(
                            "A pszichológus inaktív.");
                    }
                }

                if (specializationId != null)
                {
                    specialization = _repositories.Specializations
                        .GetById(specializationId)
                        ?? throw new BusinessException(
                            "A szakterület nem található.");

                    if (!specialization.Active)
                    {
                        throw new BusinessException(
                            "A szakterület inaktív.");
                    }
                }

                if (psychologist != null &&
                    specialization != null &&
                    !psychologist.Specializations.Any(s =>
                        s.IdentificationNumber ==
                        specialization.IdentificationNumber))
                {
                    throw new BusinessException(
                        "A pszichológus nem rendelkezik "
                        + "a kiválasztott szakterülettel.");
                }

                if (psychologist != null)
                {
                    bool duplicate = _repositories.WaitingList
                        .GetAll()
                        .Any(w =>
                            w.Client.IdentificationNumber ==
                                client.IdentificationNumber &&
                            w.Psychologist?.IdentificationNumber ==
                                psychologistId &&
                            w.Status == WaitingListStatus.Active);

                    if (duplicate)
                    {
                        throw new BusinessException(
                            "Már van aktív várólista-bejegyzés "
                            + "ehhez a pszichológushoz.");
                    }
                }

                var occupiedIds = _repositories.Bookings
                    .GetAll()
                    .Where(b => b.Status != BookingStatus.Cancelled)
                    .Select(b => b.TimeSlot.IdentificationNumber)
                    .ToHashSet();

                bool availableSlot = _repositories.TimeSlots
                    .GetAll()
                    .Any(s =>
                        s.Active &&
                        s.Psychologist.Active &&
                        s.Specialization.Active &&
                        s.StartTime > now &&
                        !occupiedIds.Contains(s.IdentificationNumber) &&

                        DateOnly.FromDateTime(s.StartTime) >=
                            preferredStartDate &&

                        DateOnly.FromDateTime(s.StartTime) <=
                            preferredEndDate &&

                        (psychologistId == null ||
                         s.Psychologist.IdentificationNumber ==
                            psychologistId) &&

                        (specializationId == null ||
                         s.Specialization.IdentificationNumber ==
                            specializationId));

                if (availableSlot)
                {
                    throw new BusinessException(
                        "Van megfelelő szabad időpont, "
                        + "ezért várólista nem szükséges.");
                }

                var entry = new WaitingListEntry(
                    Guid.NewGuid().ToString(),
                    client,
                    psychologist,
                    specialization,
                    preferredStartDate,
                    preferredEndDate,
                    now);

                _repositories.WaitingList.Add(entry);

                return entry;
            }
        }

        public void Cancel(string waitingListId)
        {
            _session.RequireRole(Role.Client);

            lock (_repositories.SyncRoot)
            {
                var entry = _repositories.WaitingList
                    .GetById(waitingListId)
                    ?? throw new BusinessException(
                        "A várólista-bejegyzés nem található.");

                if (entry.Client.IdentificationNumber !=
                    _session.CurrentClient!.IdentificationNumber)
                {
                    throw new BusinessException(
                        "Csak saját várólista-bejegyzés "
                        + "mondható le.");
                }

                entry.Cancel();
            }
        }

        public IReadOnlyList<WaitingListEntry> GetMyEntries()
        {
            _session.RequireRole(Role.Client);

            lock (_repositories.SyncRoot)
            {
                string clientId =
                    _session.CurrentClient!.IdentificationNumber;

                return _repositories.WaitingList.GetAll()
                    .Where(w =>
                        w.Client.IdentificationNumber == clientId)
                    .OrderBy(w => w.CreatedAt)
                    .ToList();
            }
        }
    }
}