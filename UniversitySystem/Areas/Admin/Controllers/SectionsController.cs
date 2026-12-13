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
public class SectionsController:Controller {
    private readonly ISectionService _sections;
    private readonly ICourseService _courses;
    private readonly IProfessorService _professors;
    private readonly ISemesterService _semesters;

    public SectionsController(ISectionService sections, ICourseService courses, IProfessorService professors, ISemesterService semesters) {
        _sections = sections;
        _courses = courses;
        _professors = professors;
        _semesters = semesters;
    }

    public async Task<IActionResult> Index(int? semesterId, string? search, int page = 1) {
        var result = await _sections.SearchAsync(semesterId, search, page);
        return View(new ListViewModel<SectionRow> {
            Data = result.Data, Search = search, SemesterId = result.SemesterId, Semesters = result.Semesters.ToSelectList()
        });
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? semesterId) {
        var model = new FormViewModel<SectionInput>();
        if (semesterId is not null) model.Input.SemesterId = semesterId.Value;
        return View("Form", await FillAsync(model));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FormViewModel<SectionInput> model) {
        if (!ModelState.IsValid) return View("Form", await FillAsync(model));
        var result = await _sections.CreateAsync(model.Input);
        if (!result.Succeeded) {
            ModelState.AddErrors(result, "Input");
            return View("Form", await FillAsync(model));
        }
        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index), new { semesterId = model.Input.SemesterId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id) {
        var input = await _sections.GetForEditAsync(id);
        if (input is null) return NotFound();
        return View("Form", await FillAsync(new FormViewModel<SectionInput> { Id = id, Input = input }));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, FormViewModel<SectionInput> model) {
        model.Id = id;
        if (!ModelState.IsValid) return View("Form", await FillAsync(model));
        var result = await _sections.UpdateAsync(id, model.Input);
        if (result.Status == ResultStatus.NotFound) return NotFound();
        if (!result.Succeeded) {
            ModelState.AddErrors(result, "Input");
            return View("Form", await FillAsync(model));
        }
        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index), new { semesterId = model.Input.SemesterId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int? semesterId) {
        var result = await _sections.DeleteAsync(id);
        if (result.Status == ResultStatus.NotFound) return NotFound();
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index), new { semesterId });
    }

    private async Task<FormViewModel<SectionInput>> FillAsync(FormViewModel<SectionInput> model) {
        model.Courses = (await _courses.GetOptionsAsync()).ToSelectList();
        model.Professors = (await _professors.GetOptionsAsync()).ToSelectList();
        model.Semesters = (await _semesters.GetOptionsAsync()).ToSelectList();
        return model;
    }
}
