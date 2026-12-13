using UniversitySystem.Services.Common;
using UniversitySystem.ViewModels.Admin;

namespace UniversitySystem.Services.Interfaces;

public interface ISectionService {
    Task<SectionsPageViewModel> SearchAsync(int? semesterId, string? search, int page);
    Task<SectionInput?> GetForEditAsync(int id);
    Task<ServiceResult> CreateAsync(SectionInput input);
    Task<ServiceResult> UpdateAsync(int id, SectionInput input);
    Task<ServiceResult> DeleteAsync(int id);
}
