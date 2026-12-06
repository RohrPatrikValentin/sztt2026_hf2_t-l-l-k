using System;
using System.Linq;
using System.Collections.Generic;
using PsychologyConsultation.Core.Interfaces;

namespace PsychologyConsultation.Core.Repositories
{
    public class InMemoryRepository<T> : IRepository<T>
        where T : class
    {
        private readonly Dictionary<string, T> _items;

        private readonly Func<T, string> _idSelector;

        public InMemoryRepository(
            IEnumerable<T> items,
            Func<T, string> idSelector)
        {
            _idSelector = idSelector;

            _items = items.ToDictionary(idSelector);
        }

        public IReadOnlyList<T> GetAll()
        {
            return _items.Values.ToList();
        }

        public T? GetById(string id)
        {
            return _items.TryGetValue(id, out var entity)
                ? entity
                : null;
        }

        public void Add(T entity)
        {
            string id = _idSelector(entity);

            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException(
                    "Az azonosító nem lehet üres.");
            }

            if (!_items.TryAdd(id, entity))
            {
                throw new InvalidOperationException(
                    $"Az azonosító már létezik: {id}");
            }
        }

        public bool Remove(string id)
        {
            return _items.Remove(id);
        }

        public bool Exists(string id)
        {
            return _items.ContainsKey(id);
        }
    }
}