using System;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Core.Exceptions;

namespace PsychologyConsultation.Core.Models
{
    public class WaitingListEntry
    {
        public string IdentificationNumber { get; private set; }

        public Client Client { get; private set; }

        public Psychologist? Psychologist { get; private set; }

        public Specialization? Specialization { get; private set; }

        public DateOnly PreferredStartDate { get; private set; }

        public DateOnly PreferredEndDate { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public WaitingListStatus Status { get; private set; }

        public WaitingListEntry(
            string identificationNumber,
            Client client,
            Psychologist? psychologist,
            Specialization? specialization,
            DateOnly preferredStartDate,
            DateOnly preferredEndDate,
            DateTime createdAt,
            WaitingListStatus status = WaitingListStatus.Active)
        {
            IdentificationNumber = identificationNumber;
            Client = client;
            Psychologist = psychologist;
            Specialization = specialization;
            PreferredStartDate = preferredStartDate;
            PreferredEndDate = preferredEndDate;
            CreatedAt = createdAt;
            Status = status;
        }

        public void Cancel()
        {
            EnsureActive();

            Status = WaitingListStatus.Cancelled;
        }

        public void Fulfill()
        {
            EnsureActive();

            Status = WaitingListStatus.Fulfilled;
        }

        private void EnsureActive()
        {
            if (Status != WaitingListStatus.Active)
            {
                throw new BusinessException(
                    "A várólista-bejegyzés már nem aktív.");
            }
        }
    }
}