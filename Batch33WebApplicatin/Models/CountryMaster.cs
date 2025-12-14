using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Batch33WebApplicatin.Models;

public partial class CountryMaster
{
    [Key]
    public int CountryId { get; set; }

    [Required(ErrorMessage = "Please enter country")]
    [Display(Name = "Country Name")]
    public string? CountryName { get; set; }
}
