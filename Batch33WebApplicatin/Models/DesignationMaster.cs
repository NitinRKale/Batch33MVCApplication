using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Batch33WebApplicatin.Models;

public partial class DesignationMaster
{
    [Key]
    public int DesignationId { get; set; }

    [Required(ErrorMessage = "Please select designation.")]
    [Display(Name = "Designation")]
    public string DesignationName { get; set; }

    public bool IsDeleted { get; set; }
}
