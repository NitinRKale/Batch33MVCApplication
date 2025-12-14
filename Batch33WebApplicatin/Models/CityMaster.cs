using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Batch33WebApplicatin.Models;

public partial class CityMaster
{
    [Key]
    public int CityId { get; set; }

    [Required(ErrorMessage = "Please enter city name")]
    [Display(Name = "City Name")]
    public string? CityName { get; set; }

    // StateMaster: keep a single FK + navigation (convention-based)
    [Required(ErrorMessage = "Please Select State")]
    [Display(Name = "State Name")]
    public int StateId { get; set; }

    public virtual StateMaster? State { get; set; }
}
