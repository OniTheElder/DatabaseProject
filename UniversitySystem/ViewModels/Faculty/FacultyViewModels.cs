using System.ComponentModel.DataAnnotations;
using UniversitySystem.Helpers;
using UniversitySystem.ViewModels.Shared;

namespace UniversitySystem.ViewModels.Faculty;

public record FacultySectionRow(int Id, string CourseCode, string CourseName, string? Room, string? Schedule, int Enrolled, int Capacity, int Published) {
    public string Code => Codes.Section(CourseCode, Id);
}

public class FacultySectionsViewModel {
    public int? SemesterId { get; set; }
    public List<OptionItem> Semesters { get; set; } = [];
    public List<FacultySectionRow> Sections { get; set; } = [];
}

public record RosterRow(int StudentId, string Name, string Email, int? Level, string Department, string Status);

public class RosterViewModel {
    public int SectionId { get; set; }
    public string Code { get; set; } = "";
    public string CourseName { get; set; } = "";
    public string SemesterName { get; set; } = "";
    public List<RosterRow> Students { get; set; } = [];
}

public class MarksInput {
    public int EnrollmentId { get; set; }
    [Range(0, 40)] public decimal? CourseWork { get; set; }
    [Range(0, 25)] public decimal? Midterm { get; set; }
    [Range(0, 35)] public decimal? FinalExam { get; set; }
}

public class GradeSheetRow {
    public int EnrollmentId { get; set; }
    public int StudentId { get; set; }
    public string Name { get; set; } = "";
    public decimal? CourseWork { get; set; }
    public decimal? Midterm { get; set; }
    public decimal? FinalExam { get; set; }
    public decimal? Total { get; set; }
    public string? LetterGrade { get; set; }
}
