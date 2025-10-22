using System;
using System.Collections.Generic;

namespace NVE_201025_1135.DB;

public partial class Application
{
    public int Id { get; set; }

    public int TypeId { get; set; }

    public int StatusId { get; set; }

    public string? RejectionReason { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public string Purpose { get; set; } = null!;

    public int DepartmentId { get; set; }

    public int EmployeeId { get; set; }

    public string ApplicantEmail { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Department Department { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;

    public virtual GroupApplicationContact? GroupApplicationContact { get; set; }

    public virtual PersonalVisitor? PersonalVisitor { get; set; }

    public virtual StatusApplication Status { get; set; } = null!;

    public virtual TypeApplication Type { get; set; } = null!;
}
