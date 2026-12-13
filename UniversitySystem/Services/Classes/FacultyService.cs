using AutoMapper;
using UniversitySystem.Helpers;
using UniversitySystem.Migrations;
using UniversitySystem.Repositories.Interfaces;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;
using UniversitySystem.ViewModels.Faculty;

namespace UniversitySystem.Services.Classes;

public class FacultyService:IFacultyService {
    private readonly IMapper _mapper;
    private readonly ISectionRepository _sections;
    private readonly ISemesterRepository _semesters;
    private readonly IEnrollmentRepository _enrollments;
    private readonly IRepository<Grade> _grades;
    private readonly IAlertRepository _alerts;
    private readonly IUnitOfWork _uow;

    public FacultyService(ISectionRepository sections, ISemesterRepository semesters, IEnrollmentRepository enrollments,
        IRepository<Grade> grades, IAlertRepository alerts, IUnitOfWork uow, IMapper mapper) {
        _mapper = mapper;
        _sections = sections;
        _semesters = semesters;
        _enrollments = enrollments;
        _grades = grades;
        _alerts = alerts;
        _uow = uow;
    }

    public async Task<FacultySectionsViewModel> GetMySectionsAsync(int professorId, int? semesterId) {
        var dto = new FacultySectionsViewModel { Semesters = await _semesters.GetOptionsAsync() };
        dto.SemesterId = semesterId ?? (await _semesters.GetCurrentOrNextAsync(DateOnly.FromDateTime(DateTime.Today)))?.Id;
        if (dto.SemesterId is not null) dto.Sections = await _sections.ListForProfessorAsync(professorId, dto.SemesterId.Value);
        return dto;
    }

    public async Task<ServiceResult<RosterViewModel>> GetRosterAsync(int professorId, int sectionId) {
        var section = await _sections.GetWithDetailsAsync(sectionId);
        if (section is null) return ServiceResult<RosterViewModel>.NotFound();
        if (section.ProfessorId != professorId) return ServiceResult<RosterViewModel>.Forbidden();
        var students = _mapper.Map<List<RosterRow>>(await _enrollments.ListForSectionAsync(sectionId));
        return ServiceResult<RosterViewModel>.Ok(new RosterViewModel {
            SectionId = section.Id, Code = Codes.Section(section.Course.Code, section.Id), CourseName = section.Course.Name,
            SemesterName = section.Semester.Name, Students = students
        });
    }

    public async Task<ServiceResult<GradeSheetViewModel>> GetGradeSheetAsync(int professorId, int sectionId) {
        var section = await _sections.GetWithDetailsAsync(sectionId);
        if (section is null) return ServiceResult<GradeSheetViewModel>.NotFound();
        if (section.ProfessorId != professorId) return ServiceResult<GradeSheetViewModel>.Forbidden();
        var rows = _mapper.Map<List<GradeSheetRow>>(await _enrollments.ListForSectionAsync(sectionId));
        return ServiceResult<GradeSheetViewModel>.Ok(new GradeSheetViewModel {
            SectionId = section.Id, Code = Codes.Section(section.Course.Code, section.Id), CourseName = section.Course.Name,
            SemesterName = section.Semester.Name, Rows = rows
        });
    }

    public async Task<ServiceResult> SaveGradesAsync(int professorId, int sectionId, IReadOnlyList<MarksInput> marks, bool publish) {
        var section = await _sections.GetWithDetailsAsync(sectionId);
        if (section is null) return ServiceResult.NotFound();
        if (section.ProfessorId != professorId) return ServiceResult.Forbidden();
        var code = Codes.Section(section.Course.Code, section.Id);
        var enrollments = await _enrollments.ListForSectionAsync(sectionId);
        int published = 0, incomplete = 0;

        foreach (var e in enrollments) {
            var m = marks.FirstOrDefault(x => x.EnrollmentId == e.Id);
            if (m is null) continue;
            var g = e.Grades.FirstOrDefault();
            if (g is null) {
                if (m.CourseWork is null && m.Midterm is null && m.FinalExam is null) continue;
                g = new Grade { EnrollmentId = e.Id };
                _grades.Add(g);
            }
            var wasLetter = g.LetterGrade;
            g.CourseWork = m.CourseWork;
            g.Midterm = m.Midterm;
            g.FinalExam = m.FinalExam;
            g.Total = GradingPolicy.Total(m.CourseWork, m.Midterm, m.FinalExam);

            if (g.Total is null) {
                g.LetterGrade = null;
                g.GradePoints = null;
                if (publish) incomplete++;
                continue;
            }
            if (!publish && wasLetter is null) continue;

            var (letter, points) = GradingPolicy.ToLetter(g.Total.Value);
            g.LetterGrade = letter;
            g.GradePoints = points;
            e.Status = "Completed";
            published++;
            if (wasLetter == letter) continue;
            _alerts.Add(new Alert {
                StudentId = e.StudentId, AlertType = "GradePosted", CreateAt = DateTime.Now,
                Message = $"Your grade for {code} — {section.Course.Name} is {letter} ({g.Total:0.##})."
            });
            if (g.Total < GradingPolicy.LowGradeThreshold)
                _alerts.Add(new Alert {
                    StudentId = e.StudentId, AlertType = "LowGrade", CreateAt = DateTime.Now,
                    Message = $"Your total in {section.Course.Code} is {g.Total:0.##}, below {GradingPolicy.LowGradeThreshold}. Talk to your advisor."
                });
        }
        await _uow.SaveChangesAsync();
        if (!publish) return ServiceResult.Ok("Draft saved. Students can't see it yet.");
        return ServiceResult.Ok(incomplete == 0
            ? $"Published {published} grades."
            : $"Published {published} grades. {incomplete} students are missing marks and stay as drafts.");
    }
}
