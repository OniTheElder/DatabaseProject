using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversitySystem.Helpers;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ReportsController:Controller {
    private readonly IReportService _reports;

    public ReportsController(IReportService reports) {
        _reports = reports;
    }

    public async Task<IActionResult> Index(int? semesterId) => View(await _reports.GetAsync(semesterId));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SendAdvisingAlerts(int? semesterId) {
        var result = await _reports.SendAdvisingAlertsAsync();
        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index), new { semesterId });
    }
}
