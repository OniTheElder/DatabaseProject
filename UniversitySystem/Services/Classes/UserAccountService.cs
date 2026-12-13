using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UniversitySystem.Data;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;

namespace UniversitySystem.Services.Classes;

public class UserAccountService:IUserAccountService {
    private readonly UserManager<ApplicationUser> _users;

    public UserAccountService(UserManager<ApplicationUser> users) {
        _users = users;
    }

    public Task<bool> EmailTakenAsync(string email, int? exceptStudentId = null, int? exceptProfessorId = null)
        => _users.Users.AnyAsync(u => u.Email == email
            && (exceptStudentId == null || u.StudentId != exceptStudentId)
            && (exceptProfessorId == null || u.ProfessorId != exceptProfessorId));

    public async Task<ServiceResult> CreateAsync(string email, string password, string role, int? studentId, int? professorId) {
        var user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true, StudentId = studentId, ProfessorId = professorId };
        var result = await _users.CreateAsync(user, password);
        if (!result.Succeeded)
            return ServiceResult.Invalid(result.Errors.Select(e => new FieldError(
                e.Code.StartsWith("Password") ? "InitialPassword" : "Email", e.Description)));
        await _users.AddToRoleAsync(user, role);
        return ServiceResult.Ok();
    }

    public async Task UpdateEmailAsync(int? studentId, int? professorId, string email) {
        var user = await FindAsync(studentId, professorId);
        if (user is null || user.Email == email) return;
        user.Email = email;
        user.UserName = email;
        await _users.UpdateAsync(user);
    }

    public async Task<ServiceResult> ResetPasswordAsync(int? studentId, int? professorId, string newPassword) {
        var user = await FindAsync(studentId, professorId);
        if (user is null) return ServiceResult.Fail("This person has no account.");
        var token = await _users.GeneratePasswordResetTokenAsync(user);
        var result = await _users.ResetPasswordAsync(user, token, newPassword);
        if (!result.Succeeded) return ServiceResult.Fail(string.Join(" ", result.Errors.Select(e => e.Description)));
        await _users.SetLockoutEndDateAsync(user, null);
        return ServiceResult.Ok("Password reset.");
    }

    private Task<ApplicationUser?> FindAsync(int? studentId, int? professorId)
        => _users.Users.FirstOrDefaultAsync(u => (studentId != null && u.StudentId == studentId) || (professorId != null && u.ProfessorId == professorId));
}
