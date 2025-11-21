using System.Collections.Generic;

namespace StudentRegistryApp.Domain
{
    /// <summary>
    /// Generics репозитори интерфейс – демонстрация на полиморфизъм
    /// </summary>
    public interface IRepository<T> where T : IHasId
    {
        IEnumerable<T> GetAll();
        T GetById(string id);
        void Add(T entity);
        void Update(T entity);
        void Remove(string id);
        bool Exists(string id);
    }
}
