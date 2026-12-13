using AutoMapper.QueryableExtensions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using UniversitySystem.Contexts;
using UniversitySystem.Migrations;
using UniversitySystem.Repositories.Interfaces;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Repositories.Classes;

public class SemesterRepository:Repository<Semester>, ISemesterRepository {
    private readonly IMapper _mapper;

    public SemesterRepository(ApplicationDbContext db, IMapper mapper) : base(db) {
        _mapper = mapper;
    }

    public Task<PagedList<SemesterRow>> ListAsync(int page)
        => PagedList<SemesterRow>.CreateAsync(Db.Semesters.AsNoTracking().OrderByDescending(s => s.StartDate)
            .ProjectTo<SemesterRow>(_mapper.ConfigurationProvider), page);

    public Task<bool> NameExistsAsync(string name, int? exceptId)
        => Db.Semesters.AnyAsync(s => s.Name == name && s.Id != exceptId);

    public Task<int> CountSectionsAsync(int id) => Db.Sections.CountAsync(s => s.SemesterId == id);

    public Task<List<OptionItem>> GetOptionsAsync()
        => Db.Semesters.AsNoTracking().OrderByDescending(s => s.StartDate).Select(s => new OptionItem(s.Id, s.Name)).ToListAsync();

    public Task<Semester?> GetRegistrationOpenAsync(DateOnly today)
        => Db.Semesters.AsNoTracking().Where(s => s.RegistrationStartDate <= today && today <= s.RegistrationDeadline)
            .OrderBy(s => s.StartDate).FirstOrDefaultAsync();

    public async Task<Semester?> GetCurrentOrNextAsync(DateOnly today)
        => await Db.Semesters.AsNoTracking().Where(s => s.EndDate >= today).OrderBy(s => s.StartDate).FirstOrDefaultAsync()
           ?? await Db.Semesters.AsNoTracking().OrderByDescending(s => s.StartDate).FirstOrDefaultAsync();

    public Task<Semester?> GetNextRegistrationAsync(DateOnly today)
        => Db.Semesters.AsNoTracking().Where(s => s.RegistrationDeadline >= today).OrderBy(s => s.RegistrationStartDate).FirstOrDefaultAsync();
}
