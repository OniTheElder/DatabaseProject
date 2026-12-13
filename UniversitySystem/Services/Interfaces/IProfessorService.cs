using UniversitySystem.Services.Common;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Services.Interfaces;

public interface IProfessorService {
    Task<PagedList<ProfessorRow>> SearchAsync(string? search, int? departmentId, int page);
    Task<ProfessorInput?> GetForEditAsync(int id);
    Task<ServiceResult> CreateAsync(ProfessorInput input);
    Task<ServiceResult> UpdateAsync(int id, ProfessorInput input);
    Task<ServiceResult> DeleteAsync(int id);
    Task<ServiceResult> ResetPasswordAsync(int id, string newPassword);
    Task<List<OptionItem>> GetOptionsAsync();
}
