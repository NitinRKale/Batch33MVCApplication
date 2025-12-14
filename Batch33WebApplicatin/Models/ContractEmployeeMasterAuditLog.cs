using System;
using System.Collections.Generic;

namespace Batch33WebApplicatin.Models;

public partial class ContractEmployeeMasterAuditLog
{
    public int AuditLogId { get; set; }

    public int? EmployeeId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? OperationType { get; set; }

    public DateTime OperationDate { get; set; }

    public string? ChangedBy { get; set; }
}
