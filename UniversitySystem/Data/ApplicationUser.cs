using Microsoft.AspNetCore.Identity;
using UniversitySystem.Migrations;

namespace UniversitySystem.Data;

public class ApplicationUser:IdentityUser<int> {
    public int? StudentId { get; set; }
    public int? ProfessorId { get; set; }
    public Student? Student { get; set; }
    public Professor? Professor { get; set; }
}