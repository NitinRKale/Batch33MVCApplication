using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Batch33WebApplicatin.Models;

public partial class DepartmentMaster
{
    [Key]
    public int DepartmentId { get; set; }

    [Required(ErrorMessage = "Please Enter Department Name")]
    [Display(Name ="Department Name")]
    public string DepartmentName { get; set; }

    public bool? IsDeleted { get; set; }
}
