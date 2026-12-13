using AutoMapper.QueryableExtensions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using UniversitySystem.Contexts;
using UniversitySystem.Migrations;
using UniversitySystem.Repositories.Interfaces;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Repositories.Classes;

public class DepartmentRepository:Repository<Department>, IDepartmentRepository {
    private readonly IMapper _mapper;

    public DepartmentRepository(ApplicationDbContext db, IMapper mapper) : base(db) {
        _mapper = mapper;
    }

    public Task<PagedList<DepartmentRow>> SearchAsync(string? search, int page) {
        var q = Db.Departments.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search)) q = q.Where(d => d.Name.Contains(search) || (d.Building ?? "").Contains(search));
        return PagedList<DepartmentRow>.CreateAsync(q.OrderBy(d => d.Name)
            .ProjectTo<DepartmentRow>(_mapper.ConfigurationProvider), page);
    }

    public Task<bool> NameExistsAsync(string name, int? exceptId)
        => Db.Departments.AnyAsync(d => d.Name == name && d.Id != exceptId);

    public async Task<(int Professors, int Students, int Courses)> CountUsageAsync(int id) {
        var r = await Db.Departments.Where(d => d.Id == id)
            .Select(d => new { P = d.Professors.Count, S = d.Students.Count, C = d.Courses.Count }).FirstAsync();
        return (r.P, r.S, r.C);
    }

    public Task<List<OptionItem>> GetOptionsAsync()
        => Db.Departments.AsNoTracking().OrderBy(d => d.Name).Select(d => new OptionItem(d.Id, d.Name)).ToListAsync();
}
