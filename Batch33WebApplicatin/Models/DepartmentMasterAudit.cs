using System;
using System.Collections.Generic;

namespace Batch33WebApplicatin.Models;

public partial class DepartmentMasterAudit
{
    public int AuditId { get; set; }

    public int? DepartmentId { get; set; }

    public string Operation { get; set; } = null!;

    public DateTime OperationDate { get; set; }

    public string? ChangedBy { get; set; }
}
