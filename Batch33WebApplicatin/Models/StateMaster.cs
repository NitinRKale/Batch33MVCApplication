using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Batch33WebApplicatin.Models;

public partial class StateMaster
{
    [Key]
    public int StateId { get; set; }

    [Required(ErrorMessage = "Please enter state name")]
    [Display(Name = "State Name")]
    public string? StateName { get; set; }


    // CountryMaster: keep a single FK + navigation (convention-based)
    [Required(ErrorMessage = "Please Select Country")]
    [Display(Name = "Country Name")]
    public int CountryId { get; set; }

    public virtual CountryMaster? Country { get; set; }
}
