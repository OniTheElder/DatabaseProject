using UniversitySystem.ViewModels.Admin;


namespace UniversitySystem.Repositories.Interfaces;

public interface IReportRepository {
    Task<List<DepartmentCount>> EnrollmentByDepartmentAsync(int semesterId);
    Task<List<GradeBucket>> GradeDistributionAsync(int semesterId);
    Task<TotalsStats> TotalsStatsAsync(int semesterId);
    Task<List<NearlyFullSection>> NearlyFullSectionsAsync(int semesterId);
    Task<List<AtRiskStudent>> AtRiskStudentsAsync();
    Task<int> SectionCountAsync(int semesterId);
}
