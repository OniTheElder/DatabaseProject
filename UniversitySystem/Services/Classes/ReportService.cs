using UniversitySystem.Migrations;
using UniversitySystem.Repositories.Interfaces;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;
using UniversitySystem.ViewModels.Admin;

namespace UniversitySystem.Services.Classes;

public class ReportService:IReportService {
    private static readonly string[] Letters = ["A", "B+", "B", "C+", "C", "D+", "D", "F"];

    private readonly IReportRepository _reports;
    private readonly ISemesterRepository _semesters;
    private readonly IAlertRepository _alerts;
    private readonly IUnitOfWork _uow;

    public ReportService(IReportRepository reports, ISemesterRepository semesters, IAlertRepository alerts, IUnitOfWork uow) {
        _reports = reports;
        _semesters = semesters;
        _alerts = alerts;
        _uow = uow;
    }

    public async Task<ReportViewModel?> GetAsync(int? semesterId) {
        var semester = semesterId is null
            ? await _semesters.GetCurrentOrNextAsync(DateOnly.FromDateTime(DateTime.Today))
            : await _semesters.GetByIdAsync(semesterId.Value);
        if (semester is null) return null;
        var buckets = await _reports.GradeDistributionAsync(semester.Id);
        return new ReportViewModel {
            SemesterId = semester.Id, SemesterName = semester.Name,
            Sections = await _reports.SectionCountAsync(semester.Id),
            ByDepartment = await _reports.EnrollmentByDepartmentAsync(semester.Id),
            Distribution = Letters.Select(l => new GradeBucket(l, buckets.FirstOrDefault(b => b.Letter == l)?.Count ?? 0)).ToList(),
            Totals = await _reports.TotalsStatsAsync(semester.Id),
            NearlyFull = await _reports.NearlyFullSectionsAsync(semester.Id),
            AtRisk = await _reports.AtRiskStudentsAsync(),
            Semesters = await _semesters.GetOptionsAsync()
        };
    }

    public async Task<ServiceResult> SendAdvisingAlertsAsync() {
        var students = await _reports.AtRiskStudentsAsync();
        foreach (var s in students)
            _alerts.Add(new Alert {
                StudentId = s.Id, AlertType = "Advising", CreateAt = DateTime.Now,
                Message = $"Your GPA is {s.Gpa:0.00}. Please book a meeting with your academic advisor."
            });
        await _uow.SaveChangesAsync();
        return ServiceResult.Ok($"Sent advising alerts to {students.Count} students.");
    }
}
