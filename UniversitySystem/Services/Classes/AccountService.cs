using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using UniversitySystem.Data;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;

namespace UniversitySystem.Services.Classes;

public class AccountService:IAccountService {
    private readonly SignInManager<ApplicationUser> _signIn;
    private readonly UserManager<ApplicationUser> _users;

    public AccountService(SignInManager<ApplicationUser> signIn, UserManager<ApplicationUser> users) {
        _signIn = signIn;
        _users = users;
    }

    public async Task<ServiceResult<string>> LoginAsync(string email, string password, bool rememberMe) {
        var result = await _signIn.PasswordSignInAsync(email, password, rememberMe, lockoutOnFailure: true);
        if (result.IsLockedOut)
            return new ServiceResult<string> { Status = ResultStatus.Invalid, Errors = [new("", "Too many failed attempts. Try again in 5 minutes.")] };
        if (!result.Succeeded)
            return new ServiceResult<string> { Status = ResultStatus.Invalid, Errors = [new("", "Wrong email or password.")] };
        var user = await _users.FindByEmailAsync(email);
        var roles = await _users.GetRolesAsync(user!);
        return ServiceResult<string>.Ok(roles.FirstOrDefault() ?? "");
    }

    public Task LogoutAsync() => _signIn.SignOutAsync();

    public async Task<ServiceResult> ChangePasswordAsync(ClaimsPrincipal principal, string currentPassword, string newPassword) {
        var user = await _users.GetUserAsync(principal);
        if (user is null) return ServiceResult.NotFound();
        var result = await _users.ChangePasswordAsync(user, currentPassword, newPassword);
        if (!result.Succeeded)
            return ServiceResult.Invalid(result.Errors.Select(e => new FieldError(
                e.Code == "PasswordMismatch" ? "CurrentPassword" : "NewPassword", e.Description)));
        await _signIn.RefreshSignInAsync(user);
        return ServiceResult.Ok("Password changed.");
    }
}
