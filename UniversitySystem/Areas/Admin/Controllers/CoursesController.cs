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
public class CoursesController:Controller {
    private readonly ICourseService _courses;
    private readonly IDepartmentService _departments;

    public CoursesController(ICourseService courses, IDepartmentService departments) {
        _courses = courses;
        _departments = departments;
    }

    public async Task<IActionResult> Index(string? search, int? departmentId, int page = 1)
        => View(new ListViewModel<CourseRow> {
            Data = await _courses.SearchAsync(search, departmentId, page), Search = search, DepartmentId = departmentId,
            Departments = (await _departments.GetOptionsAsync()).ToSelectList()
        });

    [HttpGet]
    public async Task<IActionResult> Create() => View("Form", await FillAsync(new FormViewModel<CourseInput>()));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FormViewModel<CourseInput> model) {
        if (!ModelState.IsValid) return View("Form", await FillAsync(model));
        var result = await _courses.CreateAsync(model.Input);
        if (!result.Succeeded) {
            ModelState.AddErrors(result, "Input");
            return View("Form", await FillAsync(model));
        }
        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id) {
        var input = await _courses.GetForEditAsync(id);
        if (input is null) return NotFound();
        return View("Form", await FillAsync(new FormViewModel<CourseInput> { Id = id, Input = input }));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, FormViewModel<CourseInput> model) {
        model.Id = id;
        if (!ModelState.IsValid) return View("Form", await FillAsync(model));
        var result = await _courses.UpdateAsync(id, model.Input);
        if (result.Status == ResultStatus.NotFound) return NotFound();
        if (!result.Succeeded) {
            ModelState.AddErrors(result, "Input");
            return View("Form", await FillAsync(model));
        }
        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id) {
        var result = await _courses.DeleteAsync(id);
        if (result.Status == ResultStatus.NotFound) return NotFound();
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    private async Task<FormViewModel<CourseInput>> FillAsync(FormViewModel<CourseInput> model) {
        model.Departments = (await _departments.GetOptionsAsync()).ToSelectList();
        return model;
    }
}
