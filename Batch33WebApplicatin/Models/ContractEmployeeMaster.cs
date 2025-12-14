using System;
using System.Collections.Generic;

namespace Batch33WebApplicatin.Models;

public partial class ContractEmployeeMaster
{
    public int EmployeeId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string EmailId { get; set; } = null!;

    public string EmpAddress { get; set; } = null!;

    public string EmpCity { get; set; } = null!;

    public bool EmpStatus { get; set; }

    public string EmpQualification { get; set; } = null!;

    public DateOnly BirthDate { get; set; }

    public DateOnly HireDate { get; set; }

    public string EmpGrade { get; set; } = null!;

    public decimal EmpSalary { get; set; }

    public int DepartmentId { get; set; }

    public int DesignationId { get; set; }

    public virtual DepartmentMaster Department { get; set; } = null!;

    public virtual DesignationMaster Designation { get; set; } = null!;
}
