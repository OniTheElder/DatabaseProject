using System;
using System.Collections.Generic;

namespace UniversitySystem.Migrations;

public partial class Department
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Building { get; set; }

    public string? PhoneNumber { get; set; }

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

    public virtual ICollection<Professor> Professors { get; set; } = new List<Professor>();

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
