using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversitySystem.Helpers;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;

namespace UniversitySystem.Areas.Student.Controllers;

[Area("Student")]
[Authorize(Roles = "Student")]
public class EnrollmentsController:Controller {
    private readonly IEnrollmentService _enrollments;

    public EnrollmentsController(IEnrollmentService enrollments) {
        _enrollments = enrollments;
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(int sectionId, string? returnUrl) {
        var result = await _enrollments.RegisterAsync(User.GetStudentId(), sectionId);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Catalog");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Drop(int id) {
        var result = await _enrollments.DropAsync(User.GetStudentId(), id);
        if (result.Status == ResultStatus.NotFound) return NotFound();
        if (result.Status == ResultStatus.Forbidden) return Forbid();
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction("Index", "Timetable");
    }
}
