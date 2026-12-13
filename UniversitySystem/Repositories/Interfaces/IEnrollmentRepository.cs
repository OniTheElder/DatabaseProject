using UniversitySystem.Migrations;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Repositories.Interfaces;

public interface IEnrollmentRepository:IRepository<Enrollment> {
    Task<PagedList<EnrollmentRow>> SearchAsync(string? search, int? semesterId, string? status, int page);
    Task<Enrollment?> GetWithSectionAsync(int id);
    Task<Enrollment?> FindAsync(int studentId, int sectionId);
    Task<List<Enrollment>> ListRegisteredAsync(int studentId, int semesterId);
    Task<bool> IsInCourseAsync(int studentId, int courseId, int semesterId);
    Task<int> CountRegisteredAsync(int sectionId);
    Task<List<Enrollment>> ListForStudentWithGradesAsync(int studentId);
    Task<List<Enrollment>> ListForSectionAsync(int sectionId);
    Task<List<OptionItem>> GetStudentSemestersAsync(int studentId);
}
