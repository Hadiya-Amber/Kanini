using System;
using System.Collections.Generic;

namespace APIDBFirst.Models;

public partial class Enrollment
{
    public int EnrollmentId { get; set; }

    public string StudentName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public DateTime DateJoined { get; set; }

    public int CourseId { get; set; }

    public virtual Course Course { get; set; } = null!;
}
