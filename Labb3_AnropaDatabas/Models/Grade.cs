using System;
using System.Collections.Generic;

namespace Labb3_AnropaDatabas.Models;

public partial class Grade
{
    public int GradeId { get; set; }

    public int StudentCourseId { get; set; }

    public int EmployeeId { get; set; }

    public string Grade1 { get; set; } = null!;

    public DateOnly GradeDate { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual StudentCourse StudentCourse { get; set; } = null!;
}
