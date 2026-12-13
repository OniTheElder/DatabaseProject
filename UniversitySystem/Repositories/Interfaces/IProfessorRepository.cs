using UniversitySystem.Migrations;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Repositories.Interfaces;

public interface IProfessorRepository:IRepository<Professor> {
    Task<PagedList<ProfessorRow>> SearchAsync(string? search, int? departmentId, int page);
    Task<bool> EmailExistsAsync(string email, int? exceptId);
    Task<bool> PhoneExistsAsync(string phone, int? exceptId);
    Task<int> CountSectionsAsync(int id);
    Task<Professor?> GetWithDepartmentAsync(int id);
    Task<List<OptionItem>> GetOptionsAsync();
}
