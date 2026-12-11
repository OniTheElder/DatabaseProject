using System;
using System.Collections.Generic;

namespace UniversitySystem.Migrations;

public partial class Grade
{
    public int Id { get; set; }

    public decimal? CourseWork { get; set; }

    public decimal? Midterm { get; set; }

    public decimal? FinalExam { get; set; }

    public decimal? Total { get; set; }

    public string? LetterGrade { get; set; }

    public decimal? GradePoints { get; set; }

    public int EnrollmentId { get; set; }

    public virtual Enrollment Enrollment { get; set; } = null!;
}
