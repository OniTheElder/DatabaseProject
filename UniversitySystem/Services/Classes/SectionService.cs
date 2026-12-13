using AutoMapper;
using UniversitySystem.Helpers;
using UniversitySystem.Migrations;
using UniversitySystem.Repositories.Interfaces;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;
using UniversitySystem.ViewModels.Admin;

namespace UniversitySystem.Services.Classes;

public class SectionService:ISectionService {
    private readonly IMapper _mapper;
    private readonly ISectionRepository _sections;
    private readonly ISemesterRepository _semesters;
    private readonly IUnitOfWork _uow;

    public SectionService(ISectionRepository sections, ISemesterRepository semesters, IUnitOfWork uow, IMapper mapper) {
        _mapper = mapper;
        _sections = sections;
        _semesters = semesters;
        _uow = uow;
    }

    public async Task<SectionsPageViewModel> SearchAsync(int? semesterId, string? search, int page) {
        var result = new SectionsPageViewModel { Semesters = await _semesters.GetOptionsAsync() };
        result.SemesterId = semesterId ?? (await _semesters.GetCurrentOrNextAsync(DateOnly.FromDateTime(DateTime.Today)))?.Id;
        if (result.SemesterId is not null) result.Data = await _sections.SearchAsync(result.SemesterId.Value, search, page);
        return result;
    }

    public async Task<SectionInput?> GetForEditAsync(int id) {
        var s = await _sections.GetByIdAsync(id);
        return s is null ? null : _mapper.Map<SectionInput>(s);
    }

    public async Task<ServiceResult> CreateAsync(SectionInput input) {
        var errors = await ValidateAsync(input, null);
        if (errors.Count > 0) return ServiceResult.Invalid(errors);
        var s = new Section();
        _mapper.Map(input, s);
        _sections.Add(s);
        await _uow.SaveChangesAsync();
        return ServiceResult.Ok("Section created.");
    }

    public async Task<ServiceResult> UpdateAsync(int id, SectionInput input) {
        var s = await _sections.GetByIdAsync(id);
        if (s is null) return ServiceResult.NotFound();
        var errors = await ValidateAsync(input, id);
        if (input.Capacity < (s.EnrolledCount ?? 0)) errors.Add(new("Capacity", $"{s.EnrolledCount} students are registered. Capacity can't be lower."));
        if (errors.Count > 0) return ServiceResult.Invalid(errors);
        _mapper.Map(input, s);
        await _uow.SaveChangesAsync();
        return ServiceResult.Ok("Section saved.");
    }

    public async Task<ServiceResult> DeleteAsync(int id) {
        var s = await _sections.GetByIdAsync(id);
        if (s is null) return ServiceResult.NotFound();
        var count = await _sections.CountEnrollmentsAsync(id);
        if (count > 0) return ServiceResult.Fail($"This section has {count} enrollments. Remove them first.");
        _sections.Remove(s);
        await _uow.SaveChangesAsync();
        return ServiceResult.Ok("Section deleted.");
    }

    private async Task<List<FieldError>> ValidateAsync(SectionInput input, int? id) {
        var errors = new List<FieldError>();
        var hasDays = input.Days.Count > 0;
        var hasTimes = input.StartTime is not null && input.EndTime is not null;
        if (hasDays != hasTimes) errors.Add(new("Days", "Pick days and both times, or leave the schedule empty."));
        if (hasTimes && input.EndTime <= input.StartTime) errors.Add(new("EndTime", "End time must be after the start time."));
        if (input.Days.Any(d => !ScheduleParser.AllDays.Contains(d))) errors.Add(new("Days", "Unknown day."));
        if (errors.Count > 0 || !hasDays) return errors;

        var schedule = ScheduleParser.Format(input.Days, input.StartTime!.Value, input.EndTime!.Value);
        foreach (var other in await _sections.ListInSemesterAsync(input.SemesterId, id)) {
            if (!ScheduleParser.Overlaps(schedule, other.Schedule)) continue;
            var code = Codes.Section(other.Course.Code, other.Id);
            if (other.ProfessorId == input.ProfessorId)
                errors.Add(new("ProfessorId", $"This professor already teaches {code} at {ScheduleParser.Display(other.Schedule)}."));
            if (!string.IsNullOrWhiteSpace(input.Room) && string.Equals(other.Room, input.Room.Trim(), StringComparison.OrdinalIgnoreCase))
                errors.Add(new("Room", $"Room {other.Room} is taken by {code} at {ScheduleParser.Display(other.Schedule)}."));
        }
        return errors;
    }
}
