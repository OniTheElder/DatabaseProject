using UniversitySystem.Services.Common;
using UniversitySystem.ViewModels.Faculty;

namespace UniversitySystem.Services.Interfaces;

public interface IFacultyService {
    Task<FacultySectionsViewModel> GetMySectionsAsync(int professorId, int? semesterId);
    Task<ServiceResult<RosterViewModel>> GetRosterAsync(int professorId, int sectionId);
    Task<ServiceResult<GradeSheetViewModel>> GetGradeSheetAsync(int professorId, int sectionId);
    Task<ServiceResult> SaveGradesAsync(int professorId, int sectionId, IReadOnlyList<MarksInput> marks, bool publish);
}
