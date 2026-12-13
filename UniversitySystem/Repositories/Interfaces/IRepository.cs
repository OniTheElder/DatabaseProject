namespace UniversitySystem.Repositories.Interfaces;

public interface IRepository<T> where T : class {
    Task<T?> GetByIdAsync(int id);
    void Add(T entity);
    void Remove(T entity);
}
