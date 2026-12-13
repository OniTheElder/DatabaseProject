using AutoMapper;
using UniversitySystem.Migrations;
using UniversitySystem.Repositories.Interfaces;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Services.Classes;

public class ProfessorService:IProfessorService {
    private readonly IMapper _mapper;
    public static readonly string[] Titles = ["Professor", "Associate Professor", "Assistant Professor", "Lecturer"];

    private readonly IProfessorRepository _professors;
    private readonly IUserAccountService _accounts;
    private readonly IUnitOfWork _uow;

    public ProfessorService(IProfessorRepository professors, IUserAccountService accounts, IUnitOfWork uow, IMapper mapper) {
        _mapper = mapper;
        _professors = professors;
        _accounts = accounts;
        _uow = uow;
    }

    public Task<PagedList<ProfessorRow>> SearchAsync(string? search, int? departmentId, int page) => _professors.SearchAsync(search, departmentId, page);

    public async Task<ProfessorInput?> GetForEditAsync(int id) {
        var p = await _professors.GetByIdAsync(id);
        return p is null ? null : _mapper.Map<ProfessorInput>(p);
    }

    public async Task<ServiceResult> CreateAsync(ProfessorInput input) {
        var errors = await ValidateAsync(input, null);
        if (string.IsNullOrWhiteSpace(input.InitialPassword)) errors.Add(new("InitialPassword", "Give the professor an initial password."));
        if (errors.Count > 0) return ServiceResult.Invalid(errors);

        await using var tx = await _uow.BeginTransactionAsync();
        var p = new Professor();
        _mapper.Map(input, p);
        _professors.Add(p);
        await _uow.SaveChangesAsync();
        var account = await _accounts.CreateAsync(p.Email, input.InitialPassword!, "Faculty", null, p.Id);
        if (!account.Succeeded) return account;
        await tx.CommitAsync();
        return ServiceResult.Ok($"{p.Title} {p.FirstName} {p.LastName} added. They can log in with {p.Email}.");
    }

    public async Task<ServiceResult> UpdateAsync(int id, ProfessorInput input) {
        var p = await _professors.GetByIdAsync(id);
        if (p is null) return ServiceResult.NotFound();
        var errors = await ValidateAsync(input, id);
        if (errors.Count > 0) return ServiceResult.Invalid(errors);
        _mapper.Map(input, p);
        await _uow.SaveChangesAsync();
        await _accounts.UpdateEmailAsync(null, id, p.Email);
        return ServiceResult.Ok($"{p.FirstName} {p.LastName} saved.");
    }

    public async Task<ServiceResult> DeleteAsync(int id) {
        var p = await _professors.GetByIdAsync(id);
        if (p is null) return ServiceResult.NotFound();
        var sections = await _professors.CountSectionsAsync(id);
        if (sections > 0) return ServiceResult.Fail($"{p.FirstName} {p.LastName} teaches {sections} sections. Reassign them first.");
        _professors.Remove(p);
        await _uow.SaveChangesAsync();
        return ServiceResult.Ok($"{p.FirstName} {p.LastName} deleted.");
    }

    public async Task<ServiceResult> ResetPasswordAsync(int id, string newPassword) {
        if (await _professors.GetByIdAsync(id) is null) return ServiceResult.NotFound();
        return await _accounts.ResetPasswordAsync(null, id, newPassword);
    }

    public Task<List<OptionItem>> GetOptionsAsync() => _professors.GetOptionsAsync();

    private async Task<List<FieldError>> ValidateAsync(ProfessorInput input, int? id) {
        var errors = new List<FieldError>();
        var email = input.Email.Trim().ToLower();
        if (await _professors.EmailExistsAsync(email, id) || await _accounts.EmailTakenAsync(email, null, id))
            errors.Add(new("Email", "This email is already used."));
        if (await _professors.PhoneExistsAsync(input.PhoneNumber.Trim(), id))
            errors.Add(new("PhoneNumber", "This phone number is already used."));
        if (!Titles.Contains(input.Title)) errors.Add(new("Title", "Choose a title."));
        return errors;
    }
}
