namespace UniversitySystem.ViewModels.Faculty;

public class GradeSheetViewModel {
    public int SectionId { get; set; }
    public string Code { get; set; } = "";
    public string CourseName { get; set; } = "";
    public string SemesterName { get; set; } = "";
    public List<GradeSheetRow> Rows { get; set; } = [];
    public List<MarksInput> Marks { get; set; } = [];
}
