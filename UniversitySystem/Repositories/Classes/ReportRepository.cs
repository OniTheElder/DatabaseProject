using Microsoft.EntityFrameworkCore;
using UniversitySystem.Contexts;
using UniversitySystem.Helpers;
using UniversitySystem.Repositories.Interfaces;
using UniversitySystem.ViewModels.Admin;

namespace UniversitySystem.Repositories.Classes;

public class ReportRepository:IReportRepository {
    private readonly ApplicationDbContext _db;

    public ReportRepository(ApplicationDbContext db) {
        _db = db;
    }

    public Task<List<DepartmentCount>> EnrollmentByDepartmentAsync(int semesterId)
        => _db.Enrollments.AsNoTracking()
            .Where(e => e.Section.SemesterId == semesterId && e.Status != "Dropped")
            .GroupBy(e => e.Section.Course.Department.Name)
            .Select(g => new { Department = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Select(x => new DepartmentCount(x.Department, x.Count)).ToListAsync();

    public Task<List<GradeBucket>> GradeDistributionAsync(int semesterId)
        => _db.Grades.AsNoTracking()
            .Where(g => g.LetterGrade != null && g.Enrollment.Section.SemesterId == semesterId)
            .GroupBy(g => g.LetterGrade!)
            .Select(g => new GradeBucket(g.Key, g.Count())).ToListAsync();

    public async Task<TotalsStats> TotalsStatsAsync(int semesterId) {
        var q = _db.Grades.AsNoTracking().Where(g => g.LetterGrade != null && g.Total != null && g.Enrollment.Section.SemesterId == semesterId);
        var count = await q.CountAsync();
        if (count == 0) return new TotalsStats(null, null, null, 0);
        return new TotalsStats(Math.Round((await q.AverageAsync(g => g.Total))!.Value, 1), await q.MinAsync(g => g.Total), await q.MaxAsync(g => g.Total), count);
    }

    public Task<List<NearlyFullSection>> NearlyFullSectionsAsync(int semesterId)
        => _db.Sections.AsNoTracking()
            .Where(s => s.SemesterId == semesterId && s.Capacity > 0 && (s.EnrolledCount ?? 0) * 10 >= s.Capacity * 9)
            .OrderByDescending(s => (double)(s.EnrolledCount ?? 0) / s.Capacity)
            .Select(s => new NearlyFullSection(s.Id, s.Course.Code, s.Course.Name, s.EnrolledCount ?? 0, s.Capacity)).ToListAsync();

    public async Task<List<AtRiskStudent>> AtRiskStudentsAsync() {
        var rows = await _db.Grades.AsNoTracking().Where(g => g.GradePoints != null)
            .Select(g => new {
                g.Enrollment.StudentId, Name = g.Enrollment.Student.FirstName + " " + g.Enrollment.Student.LastName,
                Department = g.Enrollment.Student.Department.Name, Points = g.GradePoints!.Value, Credits = g.Enrollment.Section.Course.CreditHours
            }).ToListAsync();
        return rows.GroupBy(r => new { r.StudentId, r.Name, r.Department })
            .Select(g => new AtRiskStudent(g.Key.StudentId, g.Key.Name, g.Key.Department, GradingPolicy.Gpa(g.Select(x => (x.Points, x.Credits)))!.Value))
            .Where(s => s.Gpa < 2.0m).OrderBy(s => s.Gpa).ToList();
    }

    public Task<int> SectionCountAsync(int semesterId) => _db.Sections.CountAsync(s => s.SemesterId == semesterId);
}
