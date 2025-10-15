using System;
using System.Collections.Generic;

namespace EFCoreConsole.Models;

public partial class TrainingSession
{
    public int SessionId { get; set; }

    public string? Title { get; set; }

    public string? Category { get; set; }

    public DateOnly? Date { get; set; }

    public virtual ICollection<EmployeeTraining> EmployeeTrainings { get; set; } = new List<EmployeeTraining>();
}
