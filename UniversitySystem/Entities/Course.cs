using System;
using System.Collections.Generic;

namespace UniversitySystem.Migrations;

public partial class Course
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int CreditHours { get; set; }

    public string? Description { get; set; }

    public int DepartmentId { get; set; }

    public virtual Department Department { get; set; } = null!;

    public virtual ICollection<Section> Sections { get; set; } = new List<Section>();
}
