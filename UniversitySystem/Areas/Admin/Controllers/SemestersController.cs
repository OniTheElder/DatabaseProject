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
public class SemestersController:Controller {
    private readonly ISemesterService _semesters;

    public SemestersController(ISemesterService semesters) {
        _semesters = semesters;
    }

    public async Task<IActionResult> Index(int page = 1)
        => View(new ListViewModel<SemesterRow> { Data = await _semesters.ListAsync(page) });

    [HttpGet]
    public IActionResult Create() => View("Form", new FormViewModel<SemesterInput>());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FormViewModel<SemesterInput> model) {
        if (!ModelState.IsValid) return View("Form", model);
        var result = await _semesters.CreateAsync(model.Input);
        if (!result.Succeeded) {
            ModelState.AddErrors(result, "Input");
            return View("Form", model);
        }
        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id) {
        var input = await _semesters.GetForEditAsync(id);
        if (input is null) return NotFound();
        return View("Form", new FormViewModel<SemesterInput> { Id = id, Input = input });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, FormViewModel<SemesterInput> model) {
        model.Id = id;
        if (!ModelState.IsValid) return View("Form", model);
        var result = await _semesters.UpdateAsync(id, model.Input);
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
        var result = await _semesters.DeleteAsync(id);
        if (result.Status == ResultStatus.NotFound) return NotFound();
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
