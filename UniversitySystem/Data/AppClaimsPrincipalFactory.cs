using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using UniversitySystem.Repositories.Interfaces;

namespace UniversitySystem.Data;

public class AppClaimsPrincipalFactory
    : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole<int>> {
    private readonly IStudentRepository _students;
    private readonly IProfessorRepository _professors;

    public AppClaimsPrincipalFactory(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<int>> roleManager,
        IOptions<IdentityOptions> optionsAccessor,
        IStudentRepository students,
        IProfessorRepository professors)
        : base(userManager, roleManager, optionsAccessor) {
        _students = students;
        _professors = professors;
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user) {
        var identity = await base.GenerateClaimsAsync(user);
        if (user.StudentId is int studentId) {
            var s = await _students.GetWithDepartmentAsync(studentId);
            identity.AddClaim(new Claim("StudentId", studentId.ToString()));
            if (s is not null) {
                identity.AddClaim(new Claim("FullName", $"{s.FirstName} {s.LastName}"));
                identity.AddClaim(new Claim("Department", s.Department.Name));
            }
        } else if (user.ProfessorId is int professorId) {
            var p = await _professors.GetWithDepartmentAsync(professorId);
            identity.AddClaim(new Claim("ProfessorId", professorId.ToString()));
            if (p is not null) {
                identity.AddClaim(new Claim("FullName", $"{p.Title} {p.FirstName} {p.LastName}"));
                identity.AddClaim(new Claim("Department", p.Department.Name));
            }
        } else {
            identity.AddClaim(new Claim("FullName", "Administrator"));
            identity.AddClaim(new Claim("Department", "Registrar"));
        }
        return identity;
    }
}
