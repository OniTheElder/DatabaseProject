using UniversitySystem.Migrations;
using UniversitySystem.ViewModels.Student;

namespace UniversitySystem.Repositories.Interfaces;

public interface IAlertRepository:IRepository<Alert> {
    Task<List<AlertItem>> ListForStudentAsync(int studentId, int max);
    Task<int> CountUnreadAsync(int studentId);
    Task<List<Alert>> ListUnreadAsync(int studentId);
    Task<List<Alert>> ListAllAsync(int studentId);
}
