using System;
using System.Collections.Generic;

namespace NVE_201025_1135.DB;

public partial class Employee
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public int DepartamentId { get; set; }

    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    public virtual Department Departament { get; set; } = null!;
}
