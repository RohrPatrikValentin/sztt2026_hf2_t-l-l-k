using System;
using PsychologyConsultation.Core.Repositories;
using PsychologyConsultation.Core.Services;
using PsychologyConsultation.Core.Interfaces;

namespace PsychologyConsultation.Core.Data
{
    public class ApplicationContext
    {
        public RepositoryContext Repositories { get; }

        public SessionService Session { get; }

        public ITimeSlotService TimeSlots { get; }

        public IBookingService Bookings { get; }

        public IWaitingListService WaitingList { get; }

        public IStatisticsService Statistics { get; }

        public ISpecializationService Specializations { get; }

        public IPsychologistService Psychologists { get; }

        public ApplicationContext(
            ApplicationData data,
            TimeProvider? clock = null)
        {
            clock ??= TimeProvider.System;

            Repositories = new RepositoryContext(data);

            Session = new SessionService(Repositories);

            TimeSlots = new TimeSlotService(
                Repositories, Session, clock);

            Bookings = new BookingService(
                Repositories, Session, clock);

            WaitingList = new WaitingListService(
                Repositories, Session, clock);

            Statistics = new StatisticsService(
                Repositories, Session);

            Specializations = new SpecializationService(
                Repositories.Specializations,
                Repositories.Psychologists,
                Session);

            Psychologists = new PsychologistService(
                Repositories.Psychologists,
                Repositories.Specializations,
                Session);
        }
    }
}