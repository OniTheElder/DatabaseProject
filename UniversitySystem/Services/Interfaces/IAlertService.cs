using UniversitySystem.Services.Common;
using UniversitySystem.ViewModels.Student;

namespace UniversitySystem.Services.Interfaces;

public interface IAlertService {
    Task<List<AlertItem>> GetAlertsAsync(int studentId);
    Task<int> CountUnreadAsync(int studentId);
    Task<ServiceResult> MarkReadAsync(int studentId, int alertId);
    Task<ServiceResult> MarkAllReadAsync(int studentId);
}
