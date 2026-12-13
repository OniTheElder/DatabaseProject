using UniversitySystem.Migrations;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Repositories.Interfaces;

public interface IStudentRepository:IRepository<Student> {
    Task<PagedList<StudentRow>> SearchAsync(string? search, int? departmentId, int? level, int page);
    Task<bool> EmailExistsAsync(string email, int? exceptId);
    Task<int> CountEnrollmentsAsync(int id);
    Task<Student?> GetWithDepartmentAsync(int id);
    Task<List<OptionItem>> GetOptionsAsync();
}
