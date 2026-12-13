using Microsoft.AspNetCore.Mvc.Rendering;

namespace UniversitySystem.ViewModels.Shared;

public class ListViewModel<T> {
    public PagedList<T> Data { get; set; } = new();
    public string? Search { get; set; }
    public int? DepartmentId { get; set; }
    public int? SemesterId { get; set; }
    public int? Level { get; set; }
    public string? Status { get; set; }
    public List<SelectListItem> Departments { get; set; } = [];
    public List<SelectListItem> Semesters { get; set; } = [];
}
