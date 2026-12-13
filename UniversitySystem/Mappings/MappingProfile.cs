using AutoMapper;
using UniversitySystem.Helpers;
using UniversitySystem.Migrations;
using UniversitySystem.ViewModels.Admin;
using UniversitySystem.ViewModels.Faculty;
using UniversitySystem.ViewModels.Student;

namespace UniversitySystem.Mappings;

public class MappingProfile:Profile {
    public MappingProfile() {
        ValueTransformers.Add<string?>(s => string.IsNullOrWhiteSpace(s) ? null : s.Trim());

        CreateMap<Department, DepartmentInput>();
        CreateMap<DepartmentInput, Department>();
        CreateMap<Course, CourseInput>();
        CreateMap<CourseInput, Course>()
            .ForMember(d => d.Code, o => o.MapFrom(s => s.Code.Trim().ToUpper()));
        CreateMap<Professor, ProfessorInput>()
            .ForMember(d => d.InitialPassword, o => o.Ignore());
        CreateMap<ProfessorInput, Professor>()
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email.Trim().ToLower()));
        CreateMap<Student, StudentInput>()
            .ForMember(d => d.InitialPassword, o => o.Ignore());
        CreateMap<StudentInput, Student>()
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email.Trim().ToLower()));
        CreateMap<Semester, SemesterInput>();
        CreateMap<SemesterInput, Semester>();
        CreateMap<SectionInput, Section>()
            .ForMember(d => d.Room, o => o.MapFrom(s => s.Room == null ? null : s.Room.Trim().ToUpper()))
            .ForMember(d => d.Schedule, o => o.MapFrom(s => s.Days.Count > 0 && s.StartTime != null && s.EndTime != null
                ? ScheduleParser.Format(s.Days, s.StartTime.Value, s.EndTime.Value) : null));
        CreateMap<Section, SectionInput>()
            .ForMember(d => d.Days, o => o.Ignore())
            .ForMember(d => d.StartTime, o => o.Ignore())
            .ForMember(d => d.EndTime, o => o.Ignore())
            .AfterMap((s, d) => {
                if (string.IsNullOrWhiteSpace(s.Schedule)) return;
                var p = ScheduleParser.Parse(s.Schedule);
                d.Days = p.Days;
                d.StartTime = p.Start;
                d.EndTime = p.End;
            });

        CreateMap<Department, DepartmentRow>()
            .ForCtorParam(nameof(DepartmentRow.Professors), o => o.MapFrom(s => s.Professors.Count))
            .ForCtorParam(nameof(DepartmentRow.Students), o => o.MapFrom(s => s.Students.Count))
            .ForCtorParam(nameof(DepartmentRow.Courses), o => o.MapFrom(s => s.Courses.Count));
        CreateMap<Course, CourseRow>()
            .ForCtorParam(nameof(CourseRow.Department), o => o.MapFrom(s => s.Department.Name))
            .ForCtorParam(nameof(CourseRow.Sections), o => o.MapFrom(s => s.Sections.Count));
        CreateMap<Professor, ProfessorRow>()
            .ForCtorParam(nameof(ProfessorRow.Name), o => o.MapFrom(s => s.FirstName + " " + s.LastName))
            .ForCtorParam(nameof(ProfessorRow.Department), o => o.MapFrom(s => s.Department.Name))
            .ForCtorParam(nameof(ProfessorRow.Sections), o => o.MapFrom(s => s.Sections.Count));
        CreateMap<Student, StudentRow>()
            .ForCtorParam(nameof(StudentRow.Name), o => o.MapFrom(s => s.FirstName + " " + s.LastName))
            .ForCtorParam(nameof(StudentRow.Department), o => o.MapFrom(s => s.Department.Name))
            .ForCtorParam(nameof(StudentRow.Enrollments), o => o.MapFrom(s => s.Enrollments.Count));
        CreateMap<Semester, SemesterRow>()
            .ForMember(d => d.Sections, o => o.MapFrom(s => s.Sections.Count))
            .ForMember(d => d.Phase, o => o.Ignore());
        CreateMap<Section, SectionRow>()
            .ForCtorParam(nameof(SectionRow.CourseCode), o => o.MapFrom(s => s.Course.Code))
            .ForCtorParam(nameof(SectionRow.CourseName), o => o.MapFrom(s => s.Course.Name))
            .ForCtorParam(nameof(SectionRow.Professor), o => o.MapFrom(s => s.Professor.FirstName + " " + s.Professor.LastName))
            .ForCtorParam(nameof(SectionRow.Enrolled), o => o.MapFrom(s => s.EnrolledCount ?? 0));
        CreateMap<Section, CatalogRow>()
            .ForCtorParam(nameof(CatalogRow.SectionId), o => o.MapFrom(s => s.Id))
            .ForCtorParam(nameof(CatalogRow.CourseCode), o => o.MapFrom(s => s.Course.Code))
            .ForCtorParam(nameof(CatalogRow.CourseName), o => o.MapFrom(s => s.Course.Name))
            .ForCtorParam(nameof(CatalogRow.CreditHours), o => o.MapFrom(s => s.Course.CreditHours))
            .ForCtorParam(nameof(CatalogRow.Department), o => o.MapFrom(s => s.Course.Department.Name))
            .ForCtorParam(nameof(CatalogRow.Professor), o => o.MapFrom(s => s.Professor.FirstName + " " + s.Professor.LastName))
            .ForCtorParam(nameof(CatalogRow.Enrolled), o => o.MapFrom(s => s.EnrolledCount ?? 0));
        CreateMap<Section, FacultySectionRow>()
            .ForCtorParam(nameof(FacultySectionRow.CourseCode), o => o.MapFrom(s => s.Course.Code))
            .ForCtorParam(nameof(FacultySectionRow.CourseName), o => o.MapFrom(s => s.Course.Name))
            .ForCtorParam(nameof(FacultySectionRow.Enrolled), o => o.MapFrom(s => s.Enrollments.Count(e => e.Status != "Dropped")))
            .ForCtorParam(nameof(FacultySectionRow.Published), o => o.MapFrom(s => s.Enrollments.Count(e => e.Grades.Any(g => g.LetterGrade != null))));
        CreateMap<Enrollment, EnrollmentRow>()
            .ForCtorParam(nameof(EnrollmentRow.StudentName), o => o.MapFrom(s => s.Student.FirstName + " " + s.Student.LastName))
            .ForCtorParam(nameof(EnrollmentRow.CourseCode), o => o.MapFrom(s => s.Section.Course.Code))
            .ForCtorParam(nameof(EnrollmentRow.CourseName), o => o.MapFrom(s => s.Section.Course.Name))
            .ForCtorParam(nameof(EnrollmentRow.Semester), o => o.MapFrom(s => s.Section.Semester.Name))
            .ForCtorParam(nameof(EnrollmentRow.LetterGrade), o => o.MapFrom(s => s.Grades.Select(g => g.LetterGrade).FirstOrDefault()));
        CreateMap<Enrollment, TimetableEntry>()
            .ForCtorParam(nameof(TimetableEntry.EnrollmentId), o => o.MapFrom(s => s.Id))
            .ForCtorParam(nameof(TimetableEntry.CourseCode), o => o.MapFrom(s => s.Section.Course.Code))
            .ForCtorParam(nameof(TimetableEntry.CourseName), o => o.MapFrom(s => s.Section.Course.Name))
            .ForCtorParam(nameof(TimetableEntry.CreditHours), o => o.MapFrom(s => s.Section.Course.CreditHours))
            .ForCtorParam(nameof(TimetableEntry.Professor), o => o.MapFrom(s => s.Section.Professor.FirstName + " " + s.Section.Professor.LastName))
            .ForCtorParam(nameof(TimetableEntry.Room), o => o.MapFrom(s => s.Section.Room))
            .ForCtorParam(nameof(TimetableEntry.Schedule), o => o.MapFrom(s => s.Section.Schedule));
        CreateMap<Enrollment, RosterRow>()
            .ForCtorParam(nameof(RosterRow.Name), o => o.MapFrom(s => s.Student.FirstName + " " + s.Student.LastName))
            .ForCtorParam(nameof(RosterRow.Email), o => o.MapFrom(s => s.Student.Email))
            .ForCtorParam(nameof(RosterRow.Level), o => o.MapFrom(s => s.Student.Level))
            .ForCtorParam(nameof(RosterRow.Department), o => o.MapFrom(s => s.Student.Department.Name));
        CreateMap<Enrollment, GradeSheetRow>()
            .ForMember(d => d.EnrollmentId, o => o.MapFrom(s => s.Id))
            .ForMember(d => d.Name, o => o.MapFrom(s => s.Student.FirstName + " " + s.Student.LastName))
            .ForMember(d => d.CourseWork, o => o.MapFrom(s => s.Grades.Select(g => g.CourseWork).FirstOrDefault()))
            .ForMember(d => d.Midterm, o => o.MapFrom(s => s.Grades.Select(g => g.Midterm).FirstOrDefault()))
            .ForMember(d => d.FinalExam, o => o.MapFrom(s => s.Grades.Select(g => g.FinalExam).FirstOrDefault()))
            .ForMember(d => d.Total, o => o.MapFrom(s => s.Grades.Select(g => g.Total).FirstOrDefault()))
            .ForMember(d => d.LetterGrade, o => o.MapFrom(s => s.Grades.Select(g => g.LetterGrade).FirstOrDefault()));
        CreateMap<Alert, AlertItem>();
    }
}
