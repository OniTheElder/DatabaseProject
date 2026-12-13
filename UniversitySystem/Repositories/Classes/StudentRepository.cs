using AutoMapper.QueryableExtensions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using UniversitySystem.Contexts;
using UniversitySystem.Migrations;
using UniversitySystem.Repositories.Interfaces;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Repositories.Classes;

public class StudentRepository:Repository<Student>, IStudentRepository {
    private readonly IMapper _mapper;

    public StudentRepository(ApplicationDbContext db, IMapper mapper) : base(db) {
        _mapper = mapper;
    }

    public Task<PagedList<StudentRow>> SearchAsync(string? search, int? departmentId, int? level, int page) {
        var q = Db.Students.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(s => (s.FirstName + " " + s.LastName).Contains(search) || s.Email.Contains(search) || s.Id.ToString() == search);
        if (departmentId is not null) q = q.Where(s => s.DepartmentId == departmentId);
        if (level is not null) q = q.Where(s => s.Level == level);
        return PagedList<StudentRow>.CreateAsync(q.OrderBy(s => s.Id)
            .ProjectTo<StudentRow>(_mapper.ConfigurationProvider), page);
    }

    public Task<bool> EmailExistsAsync(string email, int? exceptId)
        => Db.Students.AnyAsync(s => s.Email == email && s.Id != exceptId);

    public Task<int> CountEnrollmentsAsync(int id) => Db.Enrollments.CountAsync(e => e.StudentId == id);

    public Task<Student?> GetWithDepartmentAsync(int id)
        => Db.Students.AsNoTracking().Include(s => s.Department).FirstOrDefaultAsync(s => s.Id == id);

    public Task<List<OptionItem>> GetOptionsAsync()
        => Db.Students.AsNoTracking().OrderBy(s => s.Id)
            .Select(s => new OptionItem(s.Id, s.Id + " — " + s.FirstName + " " + s.LastName)).ToListAsync();
}
