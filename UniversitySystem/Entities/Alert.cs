using System;
using System.Collections.Generic;

namespace UniversitySystem.Migrations;

public partial class Alert
{
    public int Id { get; set; }

    public string AlertType { get; set; } = null!;

    public string Message { get; set; } = null!;

    public DateTime CreateAt { get; set; }

    public bool IsRead { get; set; }

    public int StudentId { get; set; }

    public virtual Student Student { get; set; } = null!;
}
