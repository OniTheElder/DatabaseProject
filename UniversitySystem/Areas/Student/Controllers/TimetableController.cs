using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversitySystem.Helpers;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;

namespace UniversitySystem.Areas.Student.Controllers;

[Area("Student")]
[Authorize(Roles = "Student")]
public class TimetableController:Controller {
    private readonly ITimetableService _timetable;

    public TimetableController(ITimetableService timetable) {
        _timetable = timetable;
    }

    public async Task<IActionResult> Index(int? semesterId)
        => View(await _timetable.GetTimetableAsync(User.GetStudentId(), semesterId));
}
