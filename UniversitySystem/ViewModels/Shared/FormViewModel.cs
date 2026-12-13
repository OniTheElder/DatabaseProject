using Microsoft.AspNetCore.Mvc.Rendering;

namespace UniversitySystem.ViewModels.Shared;

public class FormViewModel<TInput> where TInput : new() {
    public int? Id { get; set; }
    public TInput Input { get; set; } = new();
    public List<SelectListItem> Departments { get; set; } = [];
    public List<SelectListItem> Courses { get; set; } = [];
    public List<SelectListItem> Professors { get; set; } = [];
    public List<SelectListItem> Semesters { get; set; } = [];
    public List<SelectListItem> Students { get; set; } = [];
    public List<SelectListItem> Sections { get; set; } = [];
}
