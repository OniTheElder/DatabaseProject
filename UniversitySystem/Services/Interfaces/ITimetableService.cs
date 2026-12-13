using UniversitySystem.ViewModels.Student;


namespace UniversitySystem.Services.Interfaces;

public interface ITimetableService {
    Task<TimetableViewModel?> GetTimetableAsync(int studentId, int? semesterId);
    Task<CatalogViewModel> GetCatalogAsync(int studentId, string? search, int? departmentId, int page);
}
