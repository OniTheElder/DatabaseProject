using UniversitySystem.Migrations;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Repositories.Interfaces;

public interface ICourseRepository:IRepository<Course> {
    Task<PagedList<CourseRow>> SearchAsync(string? search, int? departmentId, int page);
    Task<bool> CodeExistsAsync(string code, int? exceptId);
    Task<int> CountSectionsAsync(int id);
    Task<List<OptionItem>> GetOptionsAsync();
}
