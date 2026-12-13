using AutoMapper.QueryableExtensions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using UniversitySystem.Contexts;
using UniversitySystem.Migrations;
using UniversitySystem.Repositories.Interfaces;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Repositories.Classes;

public class EnrollmentRepository:Repository<Enrollment>, IEnrollmentRepository {
    private readonly IMapper _mapper;

    public EnrollmentRepository(ApplicationDbContext db, IMapper mapper) : base(db) {
        _mapper = mapper;
    }

    public Task<PagedList<EnrollmentRow>> SearchAsync(string? search, int? semesterId, string? status, int page) {
        var q = Db.Enrollments.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(e => (e.Student.FirstName + " " + e.Student.LastName).Contains(search) || e.StudentId.ToString() == search
                          || e.Section.Course.Code.Contains(search) || e.Section.Course.Name.Contains(search));
        if (semesterId is not null) q = q.Where(e => e.Section.SemesterId == semesterId);
        if (!string.IsNullOrWhiteSpace(status)) q = q.Where(e => e.Status == status);
        return PagedList<EnrollmentRow>.CreateAsync(q.OrderByDescending(e => e.EnrollDate).ThenByDescending(e => e.Id)
            .ProjectTo<EnrollmentRow>(_mapper.ConfigurationProvider), page);
    }

    public Task<Enrollment?> GetWithSectionAsync(int id)
        => Db.Enrollments.Include(e => e.Grades).Include(e => e.Section).ThenInclude(s => s.Course)
            .Include(e => e.Section).ThenInclude(s => s.Semester).FirstOrDefaultAsync(e => e.Id == id);

    public Task<Enrollment?> FindAsync(int studentId, int sectionId)
        => Db.Enrollments.FirstOrDefaultAsync(e => e.StudentId == studentId && e.SectionId == sectionId);

    public Task<List<Enrollment>> ListRegisteredAsync(int studentId, int semesterId)
        => Db.Enrollments.AsNoTracking().Include(e => e.Section).ThenInclude(s => s.Course)
            .Include(e => e.Section).ThenInclude(s => s.Professor)
            .Where(e => e.StudentId == studentId && e.Status == "Registered" && e.Section.SemesterId == semesterId).ToListAsync();

    public Task<bool> IsInCourseAsync(int studentId, int courseId, int semesterId)
        => Db.Enrollments.AnyAsync(e => e.StudentId == studentId && e.Status == "Registered"
                                     && e.Section.CourseId == courseId && e.Section.SemesterId == semesterId);

    public Task<int> CountRegisteredAsync(int sectionId)
        => Db.Enrollments.CountAsync(e => e.SectionId == sectionId && e.Status == "Registered");

    public Task<List<Enrollment>> ListForStudentWithGradesAsync(int studentId)
        => Db.Enrollments.AsNoTracking().Include(e => e.Grades).Include(e => e.Section).ThenInclude(s => s.Course)
            .Include(e => e.Section).ThenInclude(s => s.Semester)
            .Where(e => e.StudentId == studentId && e.Status != "Dropped").ToListAsync();

    public Task<List<Enrollment>> ListForSectionAsync(int sectionId)
        => Db.Enrollments.Include(e => e.Grades).Include(e => e.Student).ThenInclude(s => s.Department)
            .Where(e => e.SectionId == sectionId && e.Status != "Dropped")
            .OrderBy(e => e.Student.LastName).ThenBy(e => e.Student.FirstName).ToListAsync();

    public Task<List<OptionItem>> GetStudentSemestersAsync(int studentId)
        => Db.Enrollments.AsNoTracking().Where(e => e.StudentId == studentId)
            .Select(e => e.Section.Semester).Distinct().OrderByDescending(s => s.StartDate)
            .Select(s => new OptionItem(s.Id, s.Name)).ToListAsync();
}
