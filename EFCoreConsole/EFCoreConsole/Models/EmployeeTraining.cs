using System;
using System.Collections.Generic;

namespace EFCoreConsole.Models;

public partial class EmployeeTraining
{
    public int Id { get; set; }

    public int? EmployeeId { get; set; }

    public int? SessionId { get; set; }

    public int? Score { get; set; }

    public virtual Employee? Employee { get; set; }

    public virtual TrainingSession? Session { get; set; }
}
