using PsychologyConsultation.Core.Data;
using PsychologyConsultation.Core.Interfaces;
using PsychologyConsultation.Core.Models;

namespace PsychologyConsultation.Core.Repositories
{
    public class RepositoryContext
    {
        internal object SyncRoot { get; } = new object();
        public IRepository<Client> Clients { get; }

        public IRepository<Psychologist> Psychologists { get; }

        public IRepository<Specialization> Specializations { get; }

        public IRepository<TimeSlot> TimeSlots { get; }

        public IRepository<Booking> Bookings { get; }

        public IRepository<WaitingListEntry> WaitingList { get; }

        public RepositoryContext(ApplicationData data)
        {
            Clients = new InMemoryRepository<Client>(
                data.Clients, x => x.IdentificationNumber);

            Psychologists = new InMemoryRepository<Psychologist>(
                data.Psychologists, x => x.IdentificationNumber);

            Specializations = new InMemoryRepository<Specialization>(
                data.Specializations, x => x.IdentificationNumber);

            TimeSlots = new InMemoryRepository<TimeSlot>(
                data.TimeSlots, x => x.IdentificationNumber);

            Bookings = new InMemoryRepository<Booking>(
                data.Bookings, x => x.IdentificationNumber);

            WaitingList = new InMemoryRepository<WaitingListEntry>(
                data.WaitingList, x => x.IdentificationNumber);
        }
    }
}