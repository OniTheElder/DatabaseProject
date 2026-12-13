using UniversitySystem.ViewModels.Student;


namespace UniversitySystem.Services.Interfaces;

public interface IGradeService {
    Task<StudentGradesViewModel> GetStudentGradesAsync(int studentId);
}
