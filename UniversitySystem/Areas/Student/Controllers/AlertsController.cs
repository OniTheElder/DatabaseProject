using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversitySystem.Helpers;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;

namespace UniversitySystem.Areas.Student.Controllers;

[Area("Student")]
[Authorize(Roles = "Student")]
public class AlertsController:Controller {
    private readonly IAlertService _alerts;

    public AlertsController(IAlertService alerts) {
        _alerts = alerts;
    }

    public async Task<IActionResult> Index() => View(await _alerts.GetAlertsAsync(User.GetStudentId()));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead(int id) {
        var result = await _alerts.MarkReadAsync(User.GetStudentId(), id);
        if (result.Status == ResultStatus.NotFound) return NotFound();
        if (result.Status == ResultStatus.Forbidden) return Forbid();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllRead() {
        var result = await _alerts.MarkAllReadAsync(User.GetStudentId());
        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
