using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversitySystem.Helpers;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;

namespace UniversitySystem.Areas.Student.Controllers;

[Area("Student")]
[Authorize(Roles = "Student")]
public class CatalogController:Controller {
    private readonly ITimetableService _timetable;

    public CatalogController(ITimetableService timetable) {
        _timetable = timetable;
    }

    public async Task<IActionResult> Index(string? search, int? departmentId, int page = 1) {
        ViewBag.Search = search;
        ViewBag.DepartmentId = departmentId;
        return View(await _timetable.GetCatalogAsync(User.GetStudentId(), search, departmentId, page));
    }
}
