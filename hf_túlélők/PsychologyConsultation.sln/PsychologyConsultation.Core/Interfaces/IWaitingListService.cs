using System;
using System.Collections.Generic;
using PsychologyConsultation.Core.Models;

namespace PsychologyConsultation.Core.Interfaces
{
    public interface IWaitingListService
    {
        WaitingListEntry Join(
            string? psychologistId,
            string? specializationId,
            DateOnly preferredStartDate,
            DateOnly preferredEndDate);

        void Cancel(string waitingListId);

        IReadOnlyList<WaitingListEntry> GetMyEntries();
    }
}