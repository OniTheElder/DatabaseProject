using UniversitySystem.Helpers;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.ViewModels.Student;

public record TimetableEntry(int EnrollmentId, int SectionId, string CourseCode, string CourseName, int CreditHours, string Professor, string? Room, string? Schedule) {
    public string Code => Codes.Section(CourseCode, SectionId);
}

public class TimetableViewModel {
    public int SemesterId { get; set; }
    public string SemesterName { get; set; } = "";
    public bool CanDrop { get; set; }
    public List<TimetableEntry> Entries { get; set; } = [];
    public int Credits { get; set; }
    public int MaxCredits { get; set; }
    public List<OptionItem> Semesters { get; set; } = [];
}

public record CatalogRow(int SectionId, string CourseCode, string CourseName, int CreditHours, string Department, string Professor, string? Room, string? Schedule, int Enrolled, int Capacity) {
    public string Code => Codes.Section(CourseCode, SectionId);
}

public class CatalogViewModel {
    public string? SemesterName { get; set; }
    public DateOnly? Deadline { get; set; }
    public bool RegistrationOpen { get; set; }
    public PagedList<CatalogRow> Sections { get; set; } = new();
    public HashSet<int> RegisteredSectionIds { get; set; } = [];
    public int Credits { get; set; }
    public int MaxCredits { get; set; }
    public List<OptionItem> Departments { get; set; } = [];
}

public record GradeLine(string CourseCode, string CourseName, int CreditHours, decimal? CourseWork, decimal? Midterm, decimal? FinalExam, decimal? Total, string? LetterGrade, string Status);

public class TermGrades {
    public string SemesterName { get; set; } = "";
    public List<GradeLine> Lines { get; set; } = [];
    public decimal? Gpa { get; set; }
}

public class StudentGradesViewModel {
    public List<TermGrades> Terms { get; set; } = [];
    public decimal? Cgpa { get; set; }
    public int CreditsEarned { get; set; }
    public int CreditsRequired { get; set; }
}

public record AlertItem(int Id, string AlertType, string Message, DateTime CreateAt, bool IsRead);
