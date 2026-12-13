using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using UniversitySystem.Services.Common;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.Helpers;

public static class MvcExtensions {
    public static List<SelectListItem> ToSelectList(this IEnumerable<OptionItem> options)
        => options.Select(o => new SelectListItem(o.Text, o.Id.ToString())).ToList();

    public static void AddErrors(this ModelStateDictionary ms, ServiceResult r, string prefix = "") {
        foreach (var e in r.Errors)
            ms.AddModelError(e.Field == "" ? "" : prefix == "" ? e.Field : prefix + "." + e.Field, e.Message);
    }
}
