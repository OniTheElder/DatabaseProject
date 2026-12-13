using UniversitySystem.Services.Common;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Services.Interfaces;

public interface IStudentService {
    Task<PagedList<StudentRow>> SearchAsync(string? search, int? departmentId, int? level, int page);
    Task<StudentInput?> GetForEditAsync(int id);
    Task<ServiceResult> CreateAsync(StudentInput input);
    Task<ServiceResult> UpdateAsync(int id, StudentInput input);
    Task<ServiceResult> DeleteAsync(int id);
    Task<ServiceResult> ResetPasswordAsync(int id, string newPassword);
}
