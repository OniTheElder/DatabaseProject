using AutoMapper.QueryableExtensions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using UniversitySystem.Contexts;
using UniversitySystem.Migrations;
using UniversitySystem.Repositories.Interfaces;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Repositories.Classes;

public class CourseRepository:Repository<Course>, ICourseRepository {
    private readonly IMapper _mapper;

    public CourseRepository(ApplicationDbContext db, IMapper mapper) : base(db) {
        _mapper = mapper;
    }

    public Task<PagedList<CourseRow>> SearchAsync(string? search, int? departmentId, int page) {
        var q = Db.Courses.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search)) q = q.Where(c => c.Code.Contains(search) || c.Name.Contains(search));
        if (departmentId is not null) q = q.Where(c => c.DepartmentId == departmentId);
        return PagedList<CourseRow>.CreateAsync(q.OrderBy(c => c.Code)
            .ProjectTo<CourseRow>(_mapper.ConfigurationProvider), page);
    }

    public Task<bool> CodeExistsAsync(string code, int? exceptId)
        => Db.Courses.AnyAsync(c => c.Code == code && c.Id != exceptId);

    public Task<int> CountSectionsAsync(int id) => Db.Sections.CountAsync(s => s.CourseId == id);

    public Task<List<OptionItem>> GetOptionsAsync()
        => Db.Courses.AsNoTracking().OrderBy(c => c.Code)
            .Select(c => new OptionItem(c.Id, c.Code + " — " + c.Name + " · " + c.CreditHours + " cr")).ToListAsync();
}
