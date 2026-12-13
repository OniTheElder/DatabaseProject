using UniversitySystem.Contexts;
using UniversitySystem.Repositories.Interfaces;

namespace UniversitySystem.Repositories.Classes;

public class Repository<T>:IRepository<T> where T : class {
    protected readonly ApplicationDbContext Db;

    public Repository(ApplicationDbContext db) {
        Db = db;
    }

    public async Task<T?> GetByIdAsync(int id) => await Db.Set<T>().FindAsync(id);
    public void Add(T entity) => Db.Set<T>().Add(entity);
    public void Remove(T entity) => Db.Set<T>().Remove(entity);
}
