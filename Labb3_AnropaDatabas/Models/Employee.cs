using System;
using System.Collections.Generic;

namespace Labb3_AnropaDatabas.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string PersonalNumber { get; set; } = null!;

    public string Email { get; set; } = null!;

    public int JobTitleId { get; set; }

    public int DepartmentId { get; set; }

    public DateOnly HireDate { get; set; }

    public decimal MonthlySalary { get; set; }

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual Department Department { get; set; } = null!;

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual JobTitle JobTitle { get; set; } = null!;
}
