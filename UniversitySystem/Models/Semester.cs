using System;
using System.Collections.Generic;

namespace UniversitySystem.Migrations;

public partial class Semester
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public DateOnly RegistrationStartDate { get; set; }

    public DateOnly RegistrationDeadline { get; set; }

    public virtual ICollection<Section> Sections { get; set; } = new List<Section>();
}
