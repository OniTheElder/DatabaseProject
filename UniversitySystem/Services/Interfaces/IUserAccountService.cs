using UniversitySystem.Services.Common;

namespace UniversitySystem.Services.Interfaces;

public interface IUserAccountService {
    Task<bool> EmailTakenAsync(string email, int? exceptStudentId = null, int? exceptProfessorId = null);
    Task<ServiceResult> CreateAsync(string email, string password, string role, int? studentId, int? professorId);
    Task UpdateEmailAsync(int? studentId, int? professorId, string email);
    Task<ServiceResult> ResetPasswordAsync(int? studentId, int? professorId, string newPassword);
}
