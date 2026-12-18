using System;
using System.Collections.Generic;

namespace Labb3_AnropaDatabas.Models;

public partial class JobTitle
{
    public int JobTitleId { get; set; }

    public string JobTitleName { get; set; } = null!;

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
