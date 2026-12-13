using AutoMapper;
using UniversitySystem.Migrations;
using UniversitySystem.Repositories.Interfaces;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Services.Classes;

public class StudentService:IStudentService {
    private readonly IMapper _mapper;
    private readonly IStudentRepository _students;
    private readonly IAlertRepository _alerts;
    private readonly IUserAccountService _accounts;
    private readonly IUnitOfWork _uow;

    public StudentService(IStudentRepository students, IAlertRepository alerts, IUserAccountService accounts, IUnitOfWork uow, IMapper mapper) {
        _mapper = mapper;
        _students = students;
        _alerts = alerts;
        _accounts = accounts;
        _uow = uow;
    }

    public Task<PagedList<StudentRow>> SearchAsync(string? search, int? departmentId, int? level, int page)
        => _students.SearchAsync(search, departmentId, level, page);

    public async Task<StudentInput?> GetForEditAsync(int id) {
        var s = await _students.GetByIdAsync(id);
        return s is null ? null : _mapper.Map<StudentInput>(s);
    }

    public async Task<ServiceResult> CreateAsync(StudentInput input) {
        var errors = await ValidateAsync(input, null);
        if (string.IsNullOrWhiteSpace(input.InitialPassword)) errors.Add(new("InitialPassword", "Give the student an initial password."));
        if (errors.Count > 0) return ServiceResult.Invalid(errors);

        await using var tx = await _uow.BeginTransactionAsync();
        var s = new Student();
        _mapper.Map(input, s);
        _students.Add(s);
        await _uow.SaveChangesAsync();
        var account = await _accounts.CreateAsync(s.Email, input.InitialPassword!, "Student", s.Id, null);
        if (!account.Succeeded) return account;
        await tx.CommitAsync();
        return ServiceResult.Ok($"Student {s.Id} {s.FirstName} {s.LastName} added. They can log in with {s.Email}.");
    }

    public async Task<ServiceResult> UpdateAsync(int id, StudentInput input) {
        var s = await _students.GetByIdAsync(id);
        if (s is null) return ServiceResult.NotFound();
        var errors = await ValidateAsync(input, id);
        if (errors.Count > 0) return ServiceResult.Invalid(errors);
        _mapper.Map(input, s);
        await _uow.SaveChangesAsync();
        await _accounts.UpdateEmailAsync(id, null, s.Email);
        return ServiceResult.Ok($"{s.FirstName} {s.LastName} saved.");
    }

    public async Task<ServiceResult> DeleteAsync(int id) {
        var s = await _students.GetByIdAsync(id);
        if (s is null) return ServiceResult.NotFound();
        var enrollments = await _students.CountEnrollmentsAsync(id);
        if (enrollments > 0) return ServiceResult.Fail($"{s.FirstName} {s.LastName} has {enrollments} enrollments. Delete them first.");
        foreach (var a in await _alerts.ListAllAsync(id)) _alerts.Remove(a);
        _students.Remove(s);
        await _uow.SaveChangesAsync();
        return ServiceResult.Ok($"{s.FirstName} {s.LastName} deleted.");
    }

    public async Task<ServiceResult> ResetPasswordAsync(int id, string newPassword) {
        if (await _students.GetByIdAsync(id) is null) return ServiceResult.NotFound();
        return await _accounts.ResetPasswordAsync(id, null, newPassword);
    }

    private async Task<List<FieldError>> ValidateAsync(StudentInput input, int? id) {
        var errors = new List<FieldError>();
        var email = input.Email.Trim().ToLower();
        if (await _students.EmailExistsAsync(email, id) || await _accounts.EmailTakenAsync(email, id, null))
            errors.Add(new("Email", "This email is already used."));
        if (input.DateOfBirth >= input.AdmissionDate) errors.Add(new("DateOfBirth", "Date of birth must be before admission."));
        return errors;
    }
}
