using System.Collections.Generic;
using PsychologyConsultation.Core.Models;

namespace PsychologyConsultation.Core.Interfaces
{
    public interface ISpecializationService
    {
        IReadOnlyList<Specialization> GetAll();

        Specialization Create(
            string name,
            string description);

        void Update(
            string id,
            string name,
            string description);

        void Deactivate(string id);
    }
}