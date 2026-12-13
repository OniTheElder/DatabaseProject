using UniversitySystem.Services.Common;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Services.Interfaces;

public interface ISemesterService {
    Task<PagedList<SemesterRow>> ListAsync(int page);
    Task<SemesterInput?> GetForEditAsync(int id);
    Task<ServiceResult> CreateAsync(SemesterInput input);
    Task<ServiceResult> UpdateAsync(int id, SemesterInput input);
    Task<ServiceResult> DeleteAsync(int id);
    Task<List<OptionItem>> GetOptionsAsync();
}
