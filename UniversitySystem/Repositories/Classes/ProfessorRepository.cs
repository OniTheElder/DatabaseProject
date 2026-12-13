using AutoMapper.QueryableExtensions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using UniversitySystem.Contexts;
using UniversitySystem.Migrations;
using UniversitySystem.Repositories.Interfaces;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Repositories.Classes;

public class ProfessorRepository:Repository<Professor>, IProfessorRepository {
    private readonly IMapper _mapper;

    public ProfessorRepository(ApplicationDbContext db, IMapper mapper) : base(db) {
        _mapper = mapper;
    }

    public Task<PagedList<ProfessorRow>> SearchAsync(string? search, int? departmentId, int page) {
        var q = Db.Professors.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(p => (p.FirstName + " " + p.LastName).Contains(search) || p.Email.Contains(search));
        if (departmentId is not null) q = q.Where(p => p.DepartmentId == departmentId);
        return PagedList<ProfessorRow>.CreateAsync(q.OrderBy(p => p.LastName).ThenBy(p => p.FirstName)
            .ProjectTo<ProfessorRow>(_mapper.ConfigurationProvider), page);
    }

    public Task<bool> EmailExistsAsync(string email, int? exceptId)
        => Db.Professors.AnyAsync(p => p.Email == email && p.Id != exceptId);

    public Task<bool> PhoneExistsAsync(string phone, int? exceptId)
        => Db.Professors.AnyAsync(p => p.PhoneNumber == phone && p.Id != exceptId);

    public Task<int> CountSectionsAsync(int id) => Db.Sections.CountAsync(s => s.ProfessorId == id);

    public Task<Professor?> GetWithDepartmentAsync(int id)
        => Db.Professors.AsNoTracking().Include(p => p.Department).FirstOrDefaultAsync(p => p.Id == id);

    public Task<List<OptionItem>> GetOptionsAsync()
        => Db.Professors.AsNoTracking().OrderBy(p => p.LastName)
            .Select(p => new OptionItem(p.Id, p.FirstName + " " + p.LastName + " — " + p.Department.Name)).ToListAsync();
}
