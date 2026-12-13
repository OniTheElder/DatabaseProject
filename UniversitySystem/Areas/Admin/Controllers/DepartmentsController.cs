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
public class DepartmentsController:Controller {
    private readonly IDepartmentService _departments;

    public DepartmentsController(IDepartmentService departments) {
        _departments = departments;
    }

    public async Task<IActionResult> Index(string? search, int page = 1)
        => View(new ListViewModel<DepartmentRow> { Data = await _departments.SearchAsync(search, page), Search = search });

    [HttpGet]
    public IActionResult Create() => View("Form", new FormViewModel<DepartmentInput>());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FormViewModel<DepartmentInput> model) {
        if (!ModelState.IsValid) return View("Form", model);
        var result = await _departments.CreateAsync(model.Input);
        if (!result.Succeeded) {
            ModelState.AddErrors(result, "Input");
            return View("Form", model);
        }
        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id) {
        var input = await _departments.GetForEditAsync(id);
        if (input is null) return NotFound();
        return View("Form", new FormViewModel<DepartmentInput> { Id = id, Input = input });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, FormViewModel<DepartmentInput> model) {
        model.Id = id;
        if (!ModelState.IsValid) return View("Form", model);
        var result = await _departments.UpdateAsync(id, model.Input);
        if (result.Status == ResultStatus.NotFound) return NotFound();
        if (!result.Succeeded) {
            ModelState.AddErrors(result, "Input");
            return View("Form", model);
        }
        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id) {
        var result = await _departments.DeleteAsync(id);
        if (result.Status == ResultStatus.NotFound) return NotFound();
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
