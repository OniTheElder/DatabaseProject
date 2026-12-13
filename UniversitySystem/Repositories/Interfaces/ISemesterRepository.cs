using UniversitySystem.Migrations;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Repositories.Interfaces;

public interface ISemesterRepository:IRepository<Semester> {
    Task<PagedList<SemesterRow>> ListAsync(int page);
    Task<bool> NameExistsAsync(string name, int? exceptId);
    Task<int> CountSectionsAsync(int id);
    Task<List<OptionItem>> GetOptionsAsync();
    Task<Semester?> GetRegistrationOpenAsync(DateOnly today);
    Task<Semester?> GetCurrentOrNextAsync(DateOnly today);
    Task<Semester?> GetNextRegistrationAsync(DateOnly today);
}
