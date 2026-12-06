using System;
using System.Collections.Generic;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Core.Models;

namespace PsychologyConsultation.Core.Interfaces
{
    public interface ITimeSlotService
    {
        TimeSlot Create(
            string specializationId,
            DateTime startTime,
            int durationMinutes,
            Consultation consultationType,
            decimal price);

        void Deactivate(string slotId);

        IReadOnlyList<TimeSlot> GetMyTimeSlots();

        IReadOnlyList<TimeSlot> SearchAvailable(
            string? specializationId = null,
            string? psychologistId = null,
            DateOnly? date = null);
    }
}