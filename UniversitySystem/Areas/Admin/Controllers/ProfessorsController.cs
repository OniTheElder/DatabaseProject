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
public class ProfessorsController:Controller {
    private readonly IProfessorService _professors;
    private readonly IDepartmentService _departments;

    public ProfessorsController(IProfessorService professors, IDepartmentService departments) {
        _professors = professors;
        _departments = departments;
    }

    public async Task<IActionResult> Index(string? search, int? departmentId, int page = 1)
        => View(new ListViewModel<ProfessorRow> {
            Data = await _professors.SearchAsync(search, departmentId, page), Search = search, DepartmentId = departmentId,
            Departments = (await _departments.GetOptionsAsync()).ToSelectList()
        });

    [HttpGet]
    public async Task<IActionResult> Create() => View("Form", await FillAsync(new FormViewModel<ProfessorInput>()));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FormViewModel<ProfessorInput> model) {
        if (!ModelState.IsValid) return View("Form", await FillAsync(model));
        var result = await _professors.CreateAsync(model.Input);
        if (!result.Succeeded) {
            ModelState.AddErrors(result, "Input");
            return View("Form", await FillAsync(model));
        }
        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id) {
        var input = await _professors.GetForEditAsync(id);
        if (input is null) return NotFound();
        return View("Form", await FillAsync(new FormViewModel<ProfessorInput> { Id = id, Input = input }));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, FormViewModel<ProfessorInput> model) {
        model.Id = id;
        if (!ModelState.IsValid) return View("Form", await FillAsync(model));
        var result = await _professors.UpdateAsync(id, model.Input);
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
        var result = await _professors.DeleteAsync(id);
        if (result.Status == ResultStatus.NotFound) return NotFound();
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(int id, string newPassword) {
        var result = await _professors.ResetPasswordAsync(id, newPassword ?? "");
        if (result.Status == ResultStatus.NotFound) return NotFound();
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Edit), new { id });
    }

    private async Task<FormViewModel<ProfessorInput>> FillAsync(FormViewModel<ProfessorInput> model) {
        model.Departments = (await _departments.GetOptionsAsync()).ToSelectList();
        return model;
    }
}
