using AutoMapper;
using UniversitySystem.Migrations;
using UniversitySystem.Repositories.Interfaces;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Services.Classes;

public class CourseService:ICourseService {
    private readonly IMapper _mapper;
    private readonly ICourseRepository _courses;
    private readonly IUnitOfWork _uow;

    public CourseService(ICourseRepository courses, IUnitOfWork uow, IMapper mapper) {
        _mapper = mapper;
        _courses = courses;
        _uow = uow;
    }

    public Task<PagedList<CourseRow>> SearchAsync(string? search, int? departmentId, int page) => _courses.SearchAsync(search, departmentId, page);

    public async Task<CourseInput?> GetForEditAsync(int id) {
        var c = await _courses.GetByIdAsync(id);
        return c is null ? null : _mapper.Map<CourseInput>(c);
    }

    public async Task<ServiceResult> CreateAsync(CourseInput input) {
        var code = input.Code.Trim().ToUpper();
        if (await _courses.CodeExistsAsync(code, null)) return ServiceResult.Invalid("Code", "This course code is already used.");
        var c = new Course();
        _mapper.Map(input, c);
        _courses.Add(c);
        await _uow.SaveChangesAsync();
        return ServiceResult.Ok($"Course {c.Code} created.");
    }

    public async Task<ServiceResult> UpdateAsync(int id, CourseInput input) {
        var c = await _courses.GetByIdAsync(id);
        if (c is null) return ServiceResult.NotFound();
        if (await _courses.CodeExistsAsync(input.Code.Trim().ToUpper(), id)) return ServiceResult.Invalid("Code", "This course code is already used.");
        _mapper.Map(input, c);
        await _uow.SaveChangesAsync();
        return ServiceResult.Ok($"Course {c.Code} saved.");
    }

    public async Task<ServiceResult> DeleteAsync(int id) {
        var c = await _courses.GetByIdAsync(id);
        if (c is null) return ServiceResult.NotFound();
        var sections = await _courses.CountSectionsAsync(id);
        if (sections > 0) return ServiceResult.Fail($"{c.Code} has {sections} sections. Delete them first.");
        _courses.Remove(c);
        await _uow.SaveChangesAsync();
        return ServiceResult.Ok($"Course {c.Code} deleted.");
    }

    public Task<List<OptionItem>> GetOptionsAsync() => _courses.GetOptionsAsync();
}
