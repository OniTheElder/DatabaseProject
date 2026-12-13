using System.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace UniversitySystem.Repositories.Interfaces;

public interface IUnitOfWork {
    Task<int> SaveChangesAsync();
    Task<IDbContextTransaction> BeginTransactionAsync(IsolationLevel level = IsolationLevel.ReadCommitted);
}
