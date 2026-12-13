using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversitySystem.Helpers;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class EnrollmentsController:Controller {
    private readonly IEnrollmentService _enrollments;
    private readonly ISemesterService _semesters;

    public EnrollmentsController(IEnrollmentService enrollments, ISemesterService semesters) {
        _enrollments = enrollments;
        _semesters = semesters;
    }

    public async Task<IActionResult> Index(string? search, int? semesterId, string? status, int page = 1)
        => View(new ListViewModel<EnrollmentRow> {
            Data = await _enrollments.SearchAsync(search, semesterId, status, page), Search = search, SemesterId = semesterId, Status = status,
            Semesters = (await _semesters.GetOptionsAsync()).ToSelectList()
        });

    [HttpGet]
    public async Task<IActionResult> Create() => View("Form", await FillAsync(new FormViewModel<EnrollmentInput>()));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FormViewModel<EnrollmentInput> model) {
        if (!ModelState.IsValid) return View("Form", await FillAsync(model));
        var result = await _enrollments.CreateAsync(model.Input);
        if (!result.Succeeded) {
            ModelState.AddErrors(result, "Input");
            return View("Form", await FillAsync(model));
        }
        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, string status, string? returnUrl) {
        var result = await _enrollments.ChangeStatusAsync(id, status);
        if (result.Status == ResultStatus.NotFound) return NotFound();
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string? returnUrl) {
        var result = await _enrollments.DeleteAsync(id);
        if (result.Status == ResultStatus.NotFound) return NotFound();
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction(nameof(Index));
    }

    private async Task<FormViewModel<EnrollmentInput>> FillAsync(FormViewModel<EnrollmentInput> model) {
        model.Students = (await _enrollments.GetStudentOptionsAsync()).ToSelectList();
        model.Sections = (await _enrollments.GetSectionOptionsAsync(null)).ToSelectList();
        return model;
    }
}
