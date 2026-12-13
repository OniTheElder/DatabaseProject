using AutoMapper.QueryableExtensions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using UniversitySystem.Contexts;
using UniversitySystem.Migrations;
using UniversitySystem.Repositories.Interfaces;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Faculty;
using UniversitySystem.ViewModels.Shared;
using UniversitySystem.ViewModels.Student;

namespace UniversitySystem.Repositories.Classes;

public class SectionRepository:Repository<Section>, ISectionRepository {
    private readonly IMapper _mapper;

    public SectionRepository(ApplicationDbContext db, IMapper mapper) : base(db) {
        _mapper = mapper;
    }

    public Task<PagedList<SectionRow>> SearchAsync(int semesterId, string? search, int page) {
        var q = Db.Sections.AsNoTracking().Where(s => s.SemesterId == semesterId);
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(s => s.Course.Code.Contains(search) || s.Course.Name.Contains(search)
                          || (s.Professor.FirstName + " " + s.Professor.LastName).Contains(search) || (s.Room ?? "").Contains(search));
        return PagedList<SectionRow>.CreateAsync(q.OrderBy(s => s.Course.Code).ThenBy(s => s.Id)
            .ProjectTo<SectionRow>(_mapper.ConfigurationProvider), page);
    }

    public Task<Section?> GetWithDetailsAsync(int id)
        => Db.Sections.Include(s => s.Course).Include(s => s.Semester).Include(s => s.Professor).FirstOrDefaultAsync(s => s.Id == id);

    public Task<List<Section>> ListInSemesterAsync(int semesterId, int? exceptSectionId)
        => Db.Sections.AsNoTracking().Include(s => s.Course).Include(s => s.Professor)
            .Where(s => s.SemesterId == semesterId && s.Id != exceptSectionId).ToListAsync();

    public Task<int> CountEnrollmentsAsync(int id) => Db.Enrollments.CountAsync(e => e.SectionId == id);

    public Task<List<OptionItem>> GetOptionsAsync(int? semesterId) {
        var q = Db.Sections.AsNoTracking();
        if (semesterId is not null) q = q.Where(s => s.SemesterId == semesterId);
        return q.OrderBy(s => s.Course.Code).ThenBy(s => s.Id)
            .Select(s => new OptionItem(s.Id, s.Course.Code + "·" + s.Id + " — " + s.Course.Name + " · " + s.Semester.Name
                + " (" + (s.EnrolledCount ?? 0) + "/" + s.Capacity + ")")).ToListAsync();
    }

    public Task<PagedList<CatalogRow>> CatalogAsync(int semesterId, string? search, int? departmentId, int page) {
        var q = Db.Sections.AsNoTracking().Where(s => s.SemesterId == semesterId);
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(s => s.Course.Code.Contains(search) || s.Course.Name.Contains(search)
                          || (s.Professor.FirstName + " " + s.Professor.LastName).Contains(search));
        if (departmentId is not null) q = q.Where(s => s.Course.DepartmentId == departmentId);
        return PagedList<CatalogRow>.CreateAsync(q.OrderBy(s => s.Course.Code).ThenBy(s => s.Id)
            .ProjectTo<CatalogRow>(_mapper.ConfigurationProvider), page, 15);
    }

    public Task<List<FacultySectionRow>> ListForProfessorAsync(int professorId, int semesterId)
        => Db.Sections.AsNoTracking().Where(s => s.ProfessorId == professorId && s.SemesterId == semesterId)
            .OrderBy(s => s.Course.Code)
            .ProjectTo<FacultySectionRow>(_mapper.ConfigurationProvider).ToListAsync();
}
