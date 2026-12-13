using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversitySystem.Helpers;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;
using UniversitySystem.ViewModels.Faculty;

namespace UniversitySystem.Areas.Faculty.Controllers;

[Area("Faculty")]
[Authorize(Roles = "Faculty")]
public class SectionsController:Controller {
    private readonly IFacultyService _faculty;

    public SectionsController(IFacultyService faculty) {
        _faculty = faculty;
    }

    public async Task<IActionResult> Index(int? semesterId)
        => View(await _faculty.GetMySectionsAsync(User.GetProfessorId(), semesterId));

    public async Task<IActionResult> Roster(int id) {
        var result = await _faculty.GetRosterAsync(User.GetProfessorId(), id);
        if (result.Status == ResultStatus.NotFound) return NotFound();
        if (result.Status == ResultStatus.Forbidden) return Forbid();
        return View(result.Value);
    }

    [HttpGet]
    public async Task<IActionResult> Grades(int id) {
        var result = await _faculty.GetGradeSheetAsync(User.GetProfessorId(), id);
        if (result.Status == ResultStatus.NotFound) return NotFound();
        if (result.Status == ResultStatus.Forbidden) return Forbid();
        var model = result.Value!;
        model.Marks = model.Rows.Select(r => new MarksInput {
            EnrollmentId = r.EnrollmentId, CourseWork = r.CourseWork, Midterm = r.Midterm, FinalExam = r.FinalExam
        }).ToList();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Grades(int id, GradeSheetViewModel model, bool publish) {
        if (!ModelState.IsValid) {
            var sheet = await _faculty.GetGradeSheetAsync(User.GetProfessorId(), id);
            if (sheet.Status == ResultStatus.NotFound) return NotFound();
            if (sheet.Status == ResultStatus.Forbidden) return Forbid();
            sheet.Value!.Marks = model.Marks;
            return View(sheet.Value);
        }
        var result = await _faculty.SaveGradesAsync(User.GetProfessorId(), id, model.Marks, publish);
        if (result.Status == ResultStatus.NotFound) return NotFound();
        if (result.Status == ResultStatus.Forbidden) return Forbid();
        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Grades), new { id });
    }
}
