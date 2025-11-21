using System.Collections.Generic;
using System.Linq;

namespace StudentRegistryApp.Domain
{
    /// <summary>
    /// In-memory имплементация
    /// </summary>
    public class InMemoryRepository<T> : IRepository<T> where T : IHasId
    {
        private readonly Dictionary<string, T> _store = new Dictionary<string, T>();

        public IEnumerable<T> GetAll() { return _store.Values.ToList(); }

        public T GetById(string id)
        {
            T e;
            return _store.TryGetValue(id, out e) ? e : default(T);
        }

        public bool Exists(string id) { return _store.ContainsKey(id); }

        public void Add(T entity)
        {
            if ((object)entity == null) throw new DomainValidationException("Entity не може да е null.");
            if (Exists(entity.Id)) throw new DomainValidationException("Ид '" + entity.Id + "' вече съществува.");
            _store[entity.Id] = entity;
        }

        public void Update(T entity)
        {
            if ((object)entity == null) throw new DomainValidationException("Entity не може да е null.");
            if (!Exists(entity.Id)) throw new DomainValidationException("Ид '" + entity.Id + "' не е намерен.");
            _store[entity.Id] = entity;
        }

        public void Remove(string id)
        {
            if (!_store.Remove(id))
                throw new DomainValidationException("Ид '" + id + "' не е намерен.");
        }
    }
}
