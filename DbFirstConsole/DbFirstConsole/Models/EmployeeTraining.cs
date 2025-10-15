using System;
using System.Collections.Generic;

namespace DbFirstConsole.Models;

public partial class EmployeeTraining
{
    public int Id { get; set; }

    public int? EmployeeId { get; set; }

    public int? SessionId { get; set; }

    public int? Score { get; set; }

    public virtual Employee? Employee { get; set; }


}
