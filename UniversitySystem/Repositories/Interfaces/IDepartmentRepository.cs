using UniversitySystem.Migrations;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Repositories.Interfaces;

public interface IDepartmentRepository:IRepository<Department> {
    Task<PagedList<DepartmentRow>> SearchAsync(string? search, int page);
    Task<bool> NameExistsAsync(string name, int? exceptId);
    Task<(int Professors, int Students, int Courses)> CountUsageAsync(int id);
    Task<List<OptionItem>> GetOptionsAsync();
}
