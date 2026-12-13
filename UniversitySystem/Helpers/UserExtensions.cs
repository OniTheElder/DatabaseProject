using System.Security.Claims;

namespace UniversitySystem.Helpers;

public static class UserExtensions {
    public static int GetStudentId(this ClaimsPrincipal user)   => int.Parse(user.FindFirstValue("StudentId")!);
    public static int GetProfessorId(this ClaimsPrincipal user) => int.Parse(user.FindFirstValue("ProfessorId")!);
}