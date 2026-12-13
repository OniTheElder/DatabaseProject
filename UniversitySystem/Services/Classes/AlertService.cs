using UniversitySystem.Repositories.Interfaces;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;
using UniversitySystem.ViewModels.Student;

namespace UniversitySystem.Services.Classes;

public class AlertService:IAlertService {
    private readonly IAlertRepository _alerts;
    private readonly IUnitOfWork _uow;

    public AlertService(IAlertRepository alerts, IUnitOfWork uow) {
        _alerts = alerts;
        _uow = uow;
    }

    public Task<List<AlertItem>> GetAlertsAsync(int studentId) => _alerts.ListForStudentAsync(studentId, 100);

    public Task<int> CountUnreadAsync(int studentId) => _alerts.CountUnreadAsync(studentId);

    public async Task<ServiceResult> MarkReadAsync(int studentId, int alertId) {
        var a = await _alerts.GetByIdAsync(alertId);
        if (a is null) return ServiceResult.NotFound();
        if (a.StudentId != studentId) return ServiceResult.Forbidden();
        a.IsRead = true;
        await _uow.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> MarkAllReadAsync(int studentId) {
        var unread = await _alerts.ListUnreadAsync(studentId);
        foreach (var a in unread) a.IsRead = true;
        await _uow.SaveChangesAsync();
        return ServiceResult.Ok($"Marked {unread.Count} alerts as read.");
    }
}
