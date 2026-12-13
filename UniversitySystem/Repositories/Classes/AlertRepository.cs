using AutoMapper.QueryableExtensions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using UniversitySystem.Contexts;
using UniversitySystem.Migrations;
using UniversitySystem.Repositories.Interfaces;
using UniversitySystem.ViewModels.Student;

namespace UniversitySystem.Repositories.Classes;

public class AlertRepository:Repository<Alert>, IAlertRepository {
    private readonly IMapper _mapper;

    public AlertRepository(ApplicationDbContext db, IMapper mapper) : base(db) {
        _mapper = mapper;
    }

    public Task<List<AlertItem>> ListForStudentAsync(int studentId, int max)
        => Db.Alerts.AsNoTracking().Where(a => a.StudentId == studentId).OrderByDescending(a => a.CreateAt).Take(max)
            .ProjectTo<AlertItem>(_mapper.ConfigurationProvider).ToListAsync();

    public Task<int> CountUnreadAsync(int studentId) => Db.Alerts.CountAsync(a => a.StudentId == studentId && !a.IsRead);

    public Task<List<Alert>> ListUnreadAsync(int studentId) => Db.Alerts.Where(a => a.StudentId == studentId && !a.IsRead).ToListAsync();

    public Task<List<Alert>> ListAllAsync(int studentId) => Db.Alerts.Where(a => a.StudentId == studentId).ToListAsync();
}
