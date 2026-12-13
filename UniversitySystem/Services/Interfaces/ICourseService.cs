using UniversitySystem.Services.Common;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Services.Interfaces;

public interface ICourseService {
    Task<PagedList<CourseRow>> SearchAsync(string? search, int? departmentId, int page);
    Task<CourseInput?> GetForEditAsync(int id);
    Task<ServiceResult> CreateAsync(CourseInput input);
    Task<ServiceResult> UpdateAsync(int id, CourseInput input);
    Task<ServiceResult> DeleteAsync(int id);
    Task<List<OptionItem>> GetOptionsAsync();
}
