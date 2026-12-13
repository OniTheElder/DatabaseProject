using Microsoft.Extensions.Options;
using System.Data;
using UniversitySystem.Helpers;
using UniversitySystem.Migrations;
using UniversitySystem.Repositories.Interfaces;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Services.Classes;

public class EnrollmentService:IEnrollmentService {
    public static readonly string[] Statuses = ["Registered", "Dropped", "Completed"];

    private readonly IEnrollmentRepository _enrollments;
    private readonly ISectionRepository _sections;
    private readonly IStudentRepository _students;
    private readonly IRepository<Grade> _grades;
    private readonly IAlertRepository _alerts;
    private readonly IUnitOfWork _uow;
    private readonly AcademicOptions _options;

    public EnrollmentService(IEnrollmentRepository enrollments, ISectionRepository sections, IStudentRepository students,
        IRepository<Grade> grades, IAlertRepository alerts, IUnitOfWork uow, IOptions<AcademicOptions> options) {
        _enrollments = enrollments;
        _sections = sections;
        _students = students;
        _grades = grades;
        _alerts = alerts;
        _uow = uow;
        _options = options.Value;
    }

    public Task<PagedList<EnrollmentRow>> SearchAsync(string? search, int? semesterId, string? status, int page)
        => _enrollments.SearchAsync(search, semesterId, status, page);

    public async Task<ServiceResult> CreateAsync(EnrollmentInput input) {
        if (await _students.GetByIdAsync(input.StudentId) is null) return ServiceResult.Invalid("StudentId", "Student not found.");
        var r = await EnrollAsync(input.StudentId, input.SectionId, checkWindow: false);
        return r.Succeeded ? r : ServiceResult.Invalid("SectionId", r.Message!);
    }

    public async Task<ServiceResult> ChangeStatusAsync(int enrollmentId, string status) {
        if (!Statuses.Contains(status)) return ServiceResult.Fail("Unknown status.");
        var e = await _enrollments.GetByIdAsync(enrollmentId);
        if (e is null) return ServiceResult.NotFound();
        e.Status = status;
        await _uow.SaveChangesAsync();
        return ServiceResult.Ok($"Enrollment marked {status}.");
    }

    public async Task<ServiceResult> DeleteAsync(int enrollmentId) {
        var e = await _enrollments.GetWithSectionAsync(enrollmentId);
        if (e is null) return ServiceResult.NotFound();
        foreach (var g in e.Grades.ToList()) _grades.Remove(g);
        _enrollments.Remove(e);
        await _uow.SaveChangesAsync();
        return ServiceResult.Ok("Enrollment deleted.");
    }

    public Task<List<OptionItem>> GetStudentOptionsAsync() => _students.GetOptionsAsync();

    public Task<List<OptionItem>> GetSectionOptionsAsync(int? semesterId) => _sections.GetOptionsAsync(semesterId);

    public Task<ServiceResult> RegisterAsync(int studentId, int sectionId) => EnrollAsync(studentId, sectionId, checkWindow: true);

    public async Task<ServiceResult> DropAsync(int studentId, int enrollmentId) {
        var e = await _enrollments.GetWithSectionAsync(enrollmentId);
        if (e is null) return ServiceResult.NotFound();
        if (e.StudentId != studentId) return ServiceResult.Forbidden();
        if (e.Status != "Registered") return ServiceResult.Fail("You are not registered in this section.");
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (today > e.Section.Semester.RegistrationDeadline) return ServiceResult.Fail("The drop deadline has passed.");
        e.Status = "Dropped";
        await _uow.SaveChangesAsync();
        return ServiceResult.Ok($"Dropped {e.Section.Course.Code} — {e.Section.Course.Name}.");
    }

    private async Task<ServiceResult> EnrollAsync(int studentId, int sectionId, bool checkWindow) {
        await using var tx = await _uow.BeginTransactionAsync(IsolationLevel.Serializable);
        var section = await _sections.GetWithDetailsAsync(sectionId);
        if (section is null) return ServiceResult.Fail("Section not found.");
        var code = Codes.Section(section.Course.Code, section.Id);
        var today = DateOnly.FromDateTime(DateTime.Today);

        if (checkWindow && (today < section.Semester.RegistrationStartDate || today > section.Semester.RegistrationDeadline))
            return ServiceResult.Fail($"Registration for {section.Semester.Name} is closed.");
        var existing = await _enrollments.FindAsync(studentId, sectionId);
        if (existing is not null && existing.Status != "Dropped") return ServiceResult.Fail($"Already enrolled in {code}.");
        if (await _enrollments.IsInCourseAsync(studentId, section.CourseId, section.SemesterId))
            return ServiceResult.Fail($"Already registered in another section of {section.Course.Code}.");
        if (await _enrollments.CountRegisteredAsync(sectionId) >= section.Capacity) return ServiceResult.Fail($"{code} is full.");

        var current = await _enrollments.ListRegisteredAsync(studentId, section.SemesterId);
        var clash = current.FirstOrDefault(e => ScheduleParser.Overlaps(e.Section.Schedule, section.Schedule));
        if (clash is not null)
            return ServiceResult.Fail($"{code} clashes with {Codes.Section(clash.Section.Course.Code, clash.SectionId)} ({ScheduleParser.Display(clash.Section.Schedule)}).");
        var credits = current.Sum(e => e.Section.Course.CreditHours) + section.Course.CreditHours;
        if (credits > _options.MaxCreditsPerTerm)
            return ServiceResult.Fail($"That would be {credits} credits. The limit is {_options.MaxCreditsPerTerm}.");

        if (existing is not null) {
            existing.Status = "Registered";
            existing.EnrollDate = today;
        } else {
            _enrollments.Add(new Enrollment { StudentId = studentId, SectionId = sectionId, Status = "Registered", EnrollDate = today });
        }
        _alerts.Add(new Alert {
            StudentId = studentId, AlertType = "Registration", CreateAt = DateTime.Now,
            Message = $"Registered in {code} — {section.Course.Name} ({ScheduleParser.Display(section.Schedule)})."
        });
        await _uow.SaveChangesAsync();
        await tx.CommitAsync();
        return ServiceResult.Ok($"Registered in {code} — {section.Course.Name}.");
    }
}
