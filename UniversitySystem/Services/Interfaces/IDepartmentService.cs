using UniversitySystem.Services.Common;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Services.Interfaces;

public interface IDepartmentService {
    Task<PagedList<DepartmentRow>> SearchAsync(string? search, int page);
    Task<DepartmentInput?> GetForEditAsync(int id);
    Task<ServiceResult> CreateAsync(DepartmentInput input);
    Task<ServiceResult> UpdateAsync(int id, DepartmentInput input);
    Task<ServiceResult> DeleteAsync(int id);
    Task<List<OptionItem>> GetOptionsAsync();
}
