using Microsoft.Extensions.Options;
using UniversitySystem.Helpers;
using UniversitySystem.Repositories.Interfaces;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;
using UniversitySystem.ViewModels.Student;

namespace UniversitySystem.Services.Classes;

public class GradeService:IGradeService {
    private readonly IEnrollmentRepository _enrollments;
    private readonly AcademicOptions _options;

    public GradeService(IEnrollmentRepository enrollments, IOptions<AcademicOptions> options) {
        _enrollments = enrollments;
        _options = options.Value;
    }

    public async Task<StudentGradesViewModel> GetStudentGradesAsync(int studentId) {
        var enrollments = await _enrollments.ListForStudentWithGradesAsync(studentId);
        var published = new List<(decimal Points, int Credits)>();
        var terms = enrollments.GroupBy(e => e.Section.Semester).OrderByDescending(g => g.Key.StartDate).Select(g => {
            var lines = g.OrderBy(e => e.Section.Course.Code).Select(e => {
                var grade = e.Grades.FirstOrDefault();
                var isPublished = grade?.LetterGrade is not null;
                return new GradeLine(e.Section.Course.Code, e.Section.Course.Name, e.Section.Course.CreditHours,
                    isPublished ? grade!.CourseWork : null, isPublished ? grade!.Midterm : null, isPublished ? grade!.FinalExam : null,
                    isPublished ? grade!.Total : null, grade?.LetterGrade, e.Status);
            }).ToList();
            var points = g.Where(e => e.Grades.FirstOrDefault()?.GradePoints is not null)
                .Select(e => (e.Grades.First().GradePoints!.Value, e.Section.Course.CreditHours)).ToList();
            published.AddRange(points);
            return new TermGrades { SemesterName = g.Key.Name, Lines = lines, Gpa = GradingPolicy.Gpa(points) };
        }).ToList();
        return new StudentGradesViewModel {
            Terms = terms, Cgpa = GradingPolicy.Gpa(published),
            CreditsEarned = published.Where(p => p.Points > 0).Sum(p => p.Credits), CreditsRequired = _options.CreditsRequired
        };
    }
}
