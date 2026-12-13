using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversitySystem.Helpers;
using UniversitySystem.Services.Interfaces;
using UniversitySystem.ViewModels.Account;

namespace UniversitySystem.Controllers;

public class AccountController:Controller {
    private readonly IAccountService _accounts;

    public AccountController(IAccountService accounts) {
        _accounts = accounts;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl) {
        if (User.Identity?.IsAuthenticated == true) return Home();
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model) {
        if (!ModelState.IsValid) return View(model);
        var result = await _accounts.LoginAsync(model.Email.Trim(), model.Password, model.RememberMe);
        if (!result.Succeeded) {
            ModelState.AddErrors(result);
            return View(model);
        }
        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl)) return LocalRedirect(model.ReturnUrl);
        return Home(result.Value);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout() {
        await _accounts.LogoutAsync();
        return RedirectToAction(nameof(Login));
    }

    [Authorize, HttpGet]
    public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model) {
        if (!ModelState.IsValid) return View(model);
        var result = await _accounts.ChangePasswordAsync(User, model.CurrentPassword, model.NewPassword);
        if (result.Status == Services.Common.ResultStatus.NotFound) return NotFound();
        if (!result.Succeeded) {
            ModelState.AddErrors(result);
            return View(model);
        }
        TempData["Success"] = result.Message;
        return Home();
    }

    public IActionResult AccessDenied() => View();

    public IActionResult Error() => View();

    private IActionResult Home(string? role = null) {
        role ??= User.IsInRole("Admin") ? "Admin" : User.IsInRole("Faculty") ? "Faculty" : User.IsInRole("Student") ? "Student" : "";
        return role switch {
            "Admin" => RedirectToAction("Index", "Reports", new { area = "Admin" }),
            "Faculty" => RedirectToAction("Index", "Sections", new { area = "Faculty" }),
            "Student" => RedirectToAction("Index", "Timetable", new { area = "Student" }),
            _ => RedirectToAction(nameof(Login))
        };
    }
}
