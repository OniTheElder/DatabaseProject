using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversitySystem.Helpers;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;

namespace UniversitySystem.Areas.Student.Controllers;

[Area("Student")]
[Authorize(Roles = "Student")]
public class GradesController:Controller {
    private readonly IGradeService _grades;

    public GradesController(IGradeService grades) {
        _grades = grades;
    }

    public async Task<IActionResult> Index() => View(await _grades.GetStudentGradesAsync(User.GetStudentId()));
}
