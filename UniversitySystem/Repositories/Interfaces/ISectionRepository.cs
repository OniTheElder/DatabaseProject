using UniversitySystem.Migrations;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Faculty;
using UniversitySystem.ViewModels.Shared;
using UniversitySystem.ViewModels.Student;

namespace UniversitySystem.Repositories.Interfaces;

public interface ISectionRepository:IRepository<Section> {
    Task<PagedList<SectionRow>> SearchAsync(int semesterId, string? search, int page);
    Task<Section?> GetWithDetailsAsync(int id);
    Task<List<Section>> ListInSemesterAsync(int semesterId, int? exceptSectionId);
    Task<int> CountEnrollmentsAsync(int id);
    Task<List<OptionItem>> GetOptionsAsync(int? semesterId);
    Task<PagedList<CatalogRow>> CatalogAsync(int semesterId, string? search, int? departmentId, int page);
    Task<List<FacultySectionRow>> ListForProfessorAsync(int professorId, int semesterId);
}
