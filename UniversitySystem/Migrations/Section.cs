using System;
using System.Collections.Generic;

namespace UniversitySystem.Migrations;

public partial class Section
{
    public int Id { get; set; }

    public string? Room { get; set; }

    public string? Schedule { get; set; }

    public int Capacity { get; set; }

    public int? EnrolledCount { get; set; }

    public int CourseId { get; set; }

    public int ProfessorId { get; set; }

    public int SemesterId { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public virtual Professor Professor { get; set; } = null!;

    public virtual Semester Semester { get; set; } = null!;
}
