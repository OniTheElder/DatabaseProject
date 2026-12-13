using UniversitySystem.Services.Common;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Services.Interfaces;

public interface IEnrollmentService {
    Task<PagedList<EnrollmentRow>> SearchAsync(string? search, int? semesterId, string? status, int page);
    Task<ServiceResult> CreateAsync(EnrollmentInput input);
    Task<ServiceResult> ChangeStatusAsync(int enrollmentId, string status);
    Task<ServiceResult> DeleteAsync(int enrollmentId);
    Task<List<OptionItem>> GetStudentOptionsAsync();
    Task<List<OptionItem>> GetSectionOptionsAsync(int? semesterId);
    Task<ServiceResult> RegisterAsync(int studentId, int sectionId);
    Task<ServiceResult> DropAsync(int studentId, int enrollmentId);
}
