using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using UniversitySystem.Contexts;
using UniversitySystem.Repositories.Interfaces;

namespace UniversitySystem.Repositories.Classes;

public class UnitOfWork:IUnitOfWork {
    private readonly ApplicationDbContext _db;

    public UnitOfWork(ApplicationDbContext db) {
        _db = db;
    }

    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();

    public Task<IDbContextTransaction> BeginTransactionAsync(IsolationLevel level = IsolationLevel.ReadCommitted)
        => _db.Database.BeginTransactionAsync(level);
}
