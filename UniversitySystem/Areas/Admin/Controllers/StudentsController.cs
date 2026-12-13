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
public class StudentsController:Controller {
    private readonly IStudentService _students;
    private readonly IDepartmentService _departments;

    public StudentsController(IStudentService students, IDepartmentService departments) {
        _students = students;
        _departments = departments;
    }

    public async Task<IActionResult> Index(string? search, int? departmentId, int? level, int page = 1)
        => View(new ListViewModel<StudentRow> {
            Data = await _students.SearchAsync(search, departmentId, level, page), Search = search, DepartmentId = departmentId, Level = level,
            Departments = (await _departments.GetOptionsAsync()).ToSelectList()
        });

    [HttpGet]
    public async Task<IActionResult> Create() => View("Form", await FillAsync(new FormViewModel<StudentInput>()));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FormViewModel<StudentInput> model) {
        if (!ModelState.IsValid) return View("Form", await FillAsync(model));
        var result = await _students.CreateAsync(model.Input);
        if (!result.Succeeded) {
            ModelState.AddErrors(result, "Input");
            return View("Form", await FillAsync(model));
        }
        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id) {
        var input = await _students.GetForEditAsync(id);
        if (input is null) return NotFound();
        return View("Form", await FillAsync(new FormViewModel<StudentInput> { Id = id, Input = input }));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, FormViewModel<StudentInput> model) {
        model.Id = id;
        if (!ModelState.IsValid) return View("Form", await FillAsync(model));
        var result = await _students.UpdateAsync(id, model.Input);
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
        var result = await _students.DeleteAsync(id);
        if (result.Status == ResultStatus.NotFound) return NotFound();
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(int id, string newPassword) {
        var result = await _students.ResetPasswordAsync(id, newPassword ?? "");
        if (result.Status == ResultStatus.NotFound) return NotFound();
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Edit), new { id });
    }

    private async Task<FormViewModel<StudentInput>> FillAsync(FormViewModel<StudentInput> model) {
        model.Departments = (await _departments.GetOptionsAsync()).ToSelectList();
        return model;
    }
}
