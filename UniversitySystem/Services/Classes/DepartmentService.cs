using AutoMapper;
using UniversitySystem.Migrations;
using UniversitySystem.Repositories.Interfaces;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Services.Classes;

public class DepartmentService:IDepartmentService {
    private readonly IMapper _mapper;
    private readonly IDepartmentRepository _departments;
    private readonly IUnitOfWork _uow;

    public DepartmentService(IDepartmentRepository departments, IUnitOfWork uow, IMapper mapper) {
        _mapper = mapper;
        _departments = departments;
        _uow = uow;
    }

    public Task<PagedList<DepartmentRow>> SearchAsync(string? search, int page) => _departments.SearchAsync(search, page);

    public async Task<DepartmentInput?> GetForEditAsync(int id) {
        var d = await _departments.GetByIdAsync(id);
        return d is null ? null : _mapper.Map<DepartmentInput>(d);
    }

    public async Task<ServiceResult> CreateAsync(DepartmentInput input) {
        if (await _departments.NameExistsAsync(input.Name.Trim(), null)) return ServiceResult.Invalid("Name", "A department with this name already exists.");
        var d = new Department();
        _mapper.Map(input, d);
        _departments.Add(d);
        await _uow.SaveChangesAsync();
        return ServiceResult.Ok($"Department {d.Name} created.");
    }

    public async Task<ServiceResult> UpdateAsync(int id, DepartmentInput input) {
        var d = await _departments.GetByIdAsync(id);
        if (d is null) return ServiceResult.NotFound();
        if (await _departments.NameExistsAsync(input.Name.Trim(), id)) return ServiceResult.Invalid("Name", "A department with this name already exists.");
        _mapper.Map(input, d);
        await _uow.SaveChangesAsync();
        return ServiceResult.Ok($"Department {d.Name} saved.");
    }

    public async Task<ServiceResult> DeleteAsync(int id) {
        var d = await _departments.GetByIdAsync(id);
        if (d is null) return ServiceResult.NotFound();
        var (p, s, c) = await _departments.CountUsageAsync(id);
        if (p + s + c > 0) return ServiceResult.Fail($"{d.Name} still has {p} professors, {s} students and {c} courses.");
        _departments.Remove(d);
        await _uow.SaveChangesAsync();
        return ServiceResult.Ok($"Department {d.Name} deleted.");
    }

    public Task<List<OptionItem>> GetOptionsAsync() => _departments.GetOptionsAsync();
}
