using System;
using System.Collections.Generic;

namespace UniversitySystem.Migrations;

public partial class Enrollment
{
    public int Id { get; set; }

    public DateOnly EnrollDate { get; set; }

    public string Status { get; set; } = null!;

    public int StudentId { get; set; }

    public int SectionId { get; set; }

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual Section Section { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;
}
