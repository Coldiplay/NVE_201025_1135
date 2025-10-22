using System;
using System.Collections.Generic;

namespace NVE_201025_1135.DB;

public partial class StatusApplication
{
    public int Id { get; set; }

    public string Value { get; set; } = null!;

    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();
}
