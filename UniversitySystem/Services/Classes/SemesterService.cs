using AutoMapper;
using UniversitySystem.Migrations;
using UniversitySystem.Repositories.Interfaces;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Services.Classes;

public class SemesterService:ISemesterService {
    private readonly IMapper _mapper;
    private readonly ISemesterRepository _semesters;
    private readonly IUnitOfWork _uow;

    public SemesterService(ISemesterRepository semesters, IUnitOfWork uow, IMapper mapper) {
        _mapper = mapper;
        _semesters = semesters;
        _uow = uow;
    }

    public async Task<PagedList<SemesterRow>> ListAsync(int page) {
        var list = await _semesters.ListAsync(page);
        var today = DateOnly.FromDateTime(DateTime.Today);
        foreach (var s in list.Items)
            s.Phase = today < s.RegistrationStartDate ? "Upcoming"
                : today <= s.RegistrationDeadline ? "Registration open"
                : today < s.StartDate ? "Registration closed"
                : today <= s.EndDate ? "In progress" : "Finished";
        return list;
    }

    public async Task<SemesterInput?> GetForEditAsync(int id) {
        var s = await _semesters.GetByIdAsync(id);
        return s is null ? null : _mapper.Map<SemesterInput>(s);
    }

    public async Task<ServiceResult> CreateAsync(SemesterInput input) {
        var errors = await ValidateAsync(input, null);
        if (errors.Count > 0) return ServiceResult.Invalid(errors);
        var s = new Semester();
        _mapper.Map(input, s);
        _semesters.Add(s);
        await _uow.SaveChangesAsync();
        return ServiceResult.Ok($"Semester {s.Name} created.");
    }

    public async Task<ServiceResult> UpdateAsync(int id, SemesterInput input) {
        var s = await _semesters.GetByIdAsync(id);
        if (s is null) return ServiceResult.NotFound();
        var errors = await ValidateAsync(input, id);
        if (errors.Count > 0) return ServiceResult.Invalid(errors);
        _mapper.Map(input, s);
        await _uow.SaveChangesAsync();
        return ServiceResult.Ok($"Semester {s.Name} saved.");
    }

    public async Task<ServiceResult> DeleteAsync(int id) {
        var s = await _semesters.GetByIdAsync(id);
        if (s is null) return ServiceResult.NotFound();
        var sections = await _semesters.CountSectionsAsync(id);
        if (sections > 0) return ServiceResult.Fail($"{s.Name} has {sections} sections. Delete them first.");
        _semesters.Remove(s);
        await _uow.SaveChangesAsync();
        return ServiceResult.Ok($"Semester {s.Name} deleted.");
    }

    public Task<List<OptionItem>> GetOptionsAsync() => _semesters.GetOptionsAsync();

    private async Task<List<FieldError>> ValidateAsync(SemesterInput input, int? id) {
        var errors = new List<FieldError>();
        if (await _semesters.NameExistsAsync(input.Name.Trim(), id)) errors.Add(new("Name", "A semester with this name already exists."));
        if (input.EndDate <= input.StartDate) errors.Add(new("EndDate", "End date must be after the start date."));
        if (input.RegistrationDeadline < input.RegistrationStartDate) errors.Add(new("RegistrationDeadline", "Deadline must be after registration opens."));
        if (input.RegistrationDeadline > input.EndDate) errors.Add(new("RegistrationDeadline", "Deadline must be before the semester ends."));
        return errors;
    }
}
