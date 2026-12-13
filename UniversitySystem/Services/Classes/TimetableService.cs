using AutoMapper;
using Microsoft.Extensions.Options;
using UniversitySystem.Repositories.Interfaces;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;
using UniversitySystem.ViewModels.Student;

namespace UniversitySystem.Services.Classes;

public class TimetableService:ITimetableService {
    private readonly IMapper _mapper;
    private readonly ISemesterRepository _semesters;
    private readonly ISectionRepository _sections;
    private readonly IEnrollmentRepository _enrollments;
    private readonly IDepartmentRepository _departments;
    private readonly AcademicOptions _options;

    public TimetableService(ISemesterRepository semesters, ISectionRepository sections, IEnrollmentRepository enrollments,
        IDepartmentRepository departments, IOptions<AcademicOptions> options, IMapper mapper) {
        _mapper = mapper;
        _semesters = semesters;
        _sections = sections;
        _enrollments = enrollments;
        _departments = departments;
        _options = options.Value;
    }

    public async Task<TimetableViewModel?> GetTimetableAsync(int studentId, int? semesterId) {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var semester = semesterId is null ? await _semesters.GetCurrentOrNextAsync(today) : await _semesters.GetByIdAsync(semesterId.Value);
        if (semester is null) return null;
        var entries = _mapper.Map<List<TimetableEntry>>(await _enrollments.ListRegisteredAsync(studentId, semester.Id))
            .OrderBy(e => e.CourseCode).ToList();
        return new TimetableViewModel {
            SemesterId = semester.Id, SemesterName = semester.Name, Entries = entries,
            CanDrop = today >= semester.RegistrationStartDate && today <= semester.RegistrationDeadline,
            Credits = entries.Sum(e => e.CreditHours), MaxCredits = _options.MaxCreditsPerTerm,
            Semesters = await _semesters.GetOptionsAsync()
        };
    }

    public async Task<CatalogViewModel> GetCatalogAsync(int studentId, string? search, int? departmentId, int page) {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var dto = new CatalogViewModel { MaxCredits = _options.MaxCreditsPerTerm, Departments = await _departments.GetOptionsAsync() };
        var semester = await _semesters.GetRegistrationOpenAsync(today) ?? await _semesters.GetNextRegistrationAsync(today);
        if (semester is null) return dto;
        dto.SemesterName = semester.Name;
        dto.Deadline = semester.RegistrationDeadline;
        dto.RegistrationOpen = today >= semester.RegistrationStartDate && today <= semester.RegistrationDeadline;
        dto.Sections = await _sections.CatalogAsync(semester.Id, search, departmentId, page);
        var registered = await _enrollments.ListRegisteredAsync(studentId, semester.Id);
        dto.RegisteredSectionIds = registered.Select(e => e.SectionId).ToHashSet();
        dto.Credits = registered.Sum(e => e.Section.Course.CreditHours);
        return dto;
    }
}
