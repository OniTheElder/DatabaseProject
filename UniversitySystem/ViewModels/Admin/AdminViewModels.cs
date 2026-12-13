using System.ComponentModel.DataAnnotations;
using UniversitySystem.Helpers;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.ViewModels.Admin;

public record DepartmentRow(int Id, string Name, string? Building, string? PhoneNumber, int Professors, int Students, int Courses);

public class DepartmentInput {
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [StringLength(50)] public string? Building { get; set; }
    [StringLength(11), RegularExpression(@"^\d+$", ErrorMessage = "Digits only.")] [Display(Name = "Phone number")] public string? PhoneNumber { get; set; }
}

public record CourseRow(int Id, string Code, string Name, int CreditHours, string Department, int Sections);

public class CourseInput {
    [Required, StringLength(10)] public string Code { get; set; } = "";
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Range(1, 6)] [Display(Name = "Credit hours")] public int CreditHours { get; set; } = 3;
    [StringLength(255)] public string? Description { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Choose a department.")] [Display(Name = "Department")] public int DepartmentId { get; set; }
}

public record ProfessorRow(int Id, string Name, string Title, string Email, string PhoneNumber, string Department, int Sections);

public class ProfessorInput {
    [Required, StringLength(50)] [Display(Name = "First name")] public string FirstName { get; set; } = "";
    [Required, StringLength(50)] [Display(Name = "Last name")] public string LastName { get; set; } = "";
    [Required, EmailAddress, StringLength(100)] public string Email { get; set; } = "";
    [Required, StringLength(11), RegularExpression(@"^\d+$", ErrorMessage = "Digits only.")] [Display(Name = "Phone number")] public string PhoneNumber { get; set; } = "";
    [Required] public string Title { get; set; } = "Lecturer";
    [Display(Name = "Hire date")] public DateOnly HireDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [Range(1, int.MaxValue, ErrorMessage = "Choose a department.")] [Display(Name = "Department")] public int DepartmentId { get; set; }
    [StringLength(100, MinimumLength = 8)] [Display(Name = "Initial password")] public string? InitialPassword { get; set; }
}

public record StudentRow(int Id, string Name, string Email, string PhoneNumber, int? Level, string Department, int Enrollments);

public class StudentInput {
    [Required, StringLength(100)] [Display(Name = "First name")] public string FirstName { get; set; } = "";
    [Required, StringLength(100)] [Display(Name = "Last name")] public string LastName { get; set; } = "";
    [Required, EmailAddress, StringLength(100)] public string Email { get; set; } = "";
    [Required, StringLength(11), RegularExpression(@"^\d+$", ErrorMessage = "Digits only.")] [Display(Name = "Phone number")] public string PhoneNumber { get; set; } = "";
    [Display(Name = "Date of birth")] public DateOnly DateOfBirth { get; set; } = new(2005, 1, 1);
    [RegularExpression("^[MF]$")] public string? Gender { get; set; }
    [Range(1, 5)] public int? Level { get; set; } = 1;
    [Display(Name = "Admission date")] public DateOnly AdmissionDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [Range(1, int.MaxValue, ErrorMessage = "Choose a department.")] [Display(Name = "Department")] public int DepartmentId { get; set; }
    [StringLength(100, MinimumLength = 8)] [Display(Name = "Initial password")] public string? InitialPassword { get; set; }
}

public class SemesterRow {
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public DateOnly RegistrationStartDate { get; set; }
    public DateOnly RegistrationDeadline { get; set; }
    public int Sections { get; set; }
    public string Phase { get; set; } = "";
}

public class SemesterInput {
    [Required, StringLength(20)] public string Name { get; set; } = "";
    [Display(Name = "Start date")] public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [Display(Name = "End date")] public DateOnly EndDate { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddMonths(4));
    [Display(Name = "Registration opens")] public DateOnly RegistrationStartDate { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(-14));
    [Display(Name = "Registration deadline")] public DateOnly RegistrationDeadline { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(7));
}

public record SectionRow(int Id, string CourseCode, string CourseName, string Professor, string? Room, string? Schedule, int Capacity, int Enrolled) {
    public string Code => Codes.Section(CourseCode, Id);
}

public class SectionInput {
    [Range(1, int.MaxValue, ErrorMessage = "Choose a course.")] [Display(Name = "Course")] public int CourseId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Choose a professor.")] [Display(Name = "Professor")] public int ProfessorId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Choose a semester.")] [Display(Name = "Semester")] public int SemesterId { get; set; }
    [StringLength(20)] public string? Room { get; set; }
    public List<string> Days { get; set; } = [];
    [Display(Name = "Starts")] public TimeOnly? StartTime { get; set; }
    [Display(Name = "Ends")] public TimeOnly? EndTime { get; set; }
    [Range(1, 500)] public int Capacity { get; set; } = 40;
}

public record EnrollmentRow(int Id, int StudentId, string StudentName, int SectionId, string CourseCode, string CourseName, string Semester, DateOnly EnrollDate, string Status, string? LetterGrade) {
    public string SectionCode => Codes.Section(CourseCode, SectionId);
}

public class EnrollmentInput {
    [Range(1, int.MaxValue, ErrorMessage = "Choose a student.")] [Display(Name = "Student")] public int StudentId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Choose a section.")] [Display(Name = "Section")] public int SectionId { get; set; }
}

public record DepartmentCount(string Department, int Enrollments);
public record GradeBucket(string Letter, int Count);
public record TotalsStats(decimal? Average, decimal? Min, decimal? Max, int Graded);
public record NearlyFullSection(int Id, string CourseCode, string CourseName, int Enrolled, int Capacity) {
    public string Code => Codes.Section(CourseCode, Id);
}
public record AtRiskStudent(int Id, string Name, string Department, decimal Gpa);

public class ReportViewModel {
    public int SemesterId { get; set; }
    public string SemesterName { get; set; } = "";
    public int Sections { get; set; }
    public List<DepartmentCount> ByDepartment { get; set; } = [];
    public List<GradeBucket> Distribution { get; set; } = [];
    public TotalsStats Totals { get; set; } = new(null, null, null, 0);
    public List<NearlyFullSection> NearlyFull { get; set; } = [];
    public List<AtRiskStudent> AtRisk { get; set; } = [];
    public List<OptionItem> Semesters { get; set; } = [];
}

public class SectionsPageViewModel {
    public int? SemesterId { get; set; }
    public List<OptionItem> Semesters { get; set; } = [];
    public PagedList<SectionRow> Data { get; set; } = new();
}
