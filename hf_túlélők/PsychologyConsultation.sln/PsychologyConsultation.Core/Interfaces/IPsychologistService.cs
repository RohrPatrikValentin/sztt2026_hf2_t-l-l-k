using System.Collections.Generic;
using PsychologyConsultation.Core.Models;

namespace PsychologyConsultation.Core.Interfaces
{
    public interface IPsychologistService
    {
        IReadOnlyList<Psychologist> GetAll();

        Psychologist Create(
            string name,
            string email,
            string? phoneNumber,
            IEnumerable<string> specializationIds);

        void Update(
            string id,
            string name,
            string email,
            string? phoneNumber,
            IEnumerable<string> specializationIds);

        void Deactivate(string id);
    }
}