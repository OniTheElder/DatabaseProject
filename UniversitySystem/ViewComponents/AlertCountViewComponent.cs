using Microsoft.AspNetCore.Mvc;
using UniversitySystem.Services.Interfaces;

namespace UniversitySystem.ViewComponents;

public class AlertCountViewComponent:ViewComponent {
    private readonly IAlertService _alerts;

    public AlertCountViewComponent(IAlertService alerts) {
        _alerts = alerts;
    }

    public async Task<IViewComponentResult> InvokeAsync() {
        var claim = UserClaimsPrincipal.FindFirst("StudentId")?.Value;
        return View(claim is null ? 0 : await _alerts.CountUnreadAsync(int.Parse(claim)));
    }
}
