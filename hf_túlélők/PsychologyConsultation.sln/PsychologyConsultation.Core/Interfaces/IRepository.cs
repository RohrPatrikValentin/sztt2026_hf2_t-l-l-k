using System.Collections.Generic;

namespace PsychologyConsultation.Core.Interfaces
{
    public interface IRepository<T> where T : class
    {
        IReadOnlyList<T> GetAll();

        T? GetById(string id);

        void Add(T entity);

        bool Remove(string id);

        bool Exists(string id);
    }
}