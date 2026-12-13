using System.Security.Claims;
using UniversitySystem.Services.Common;

namespace UniversitySystem.Services.Interfaces;

public interface IAccountService {
    Task<ServiceResult<string>> LoginAsync(string email, string password, bool rememberMe);
    Task LogoutAsync();
    Task<ServiceResult> ChangePasswordAsync(ClaimsPrincipal user, string currentPassword, string newPassword);
}
