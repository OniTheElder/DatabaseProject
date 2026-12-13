using UniversitySystem.Services.Common;
using UniversitySystem.ViewModels.Admin;

namespace UniversitySystem.Services.Interfaces;

public interface IReportService {
    Task<ReportViewModel?> GetAsync(int? semesterId);
    Task<ServiceResult> SendAdvisingAlertsAsync();
}
