using System;
using System.Collections.Generic;
using PsychologyConsultation.Core.Models.Statistics;

namespace PsychologyConsultation.Core.Interfaces
{
    public interface IStatisticsService
    {
        IReadOnlyList<PsychologistUtilization> GetUtilization(
            DateOnly startDate,
            DateOnly endDate);

        IReadOnlyList<SpecializationPopularity> GetPopularity(
            DateOnly startDate,
            DateOnly endDate);
    }
}