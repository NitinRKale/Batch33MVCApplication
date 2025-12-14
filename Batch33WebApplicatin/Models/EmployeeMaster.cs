using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Batch33WebApplicatin.Models;

public partial class EmployeeMaster
{
    [Key]
    public int EmployeeId { get; set; }

    [Required(ErrorMessage = "Enter First Name")]
    [StringLength(20, MinimumLength = 3, ErrorMessage = "first name must be between 3 and 20 characters.")]
    [Display(Name = "First Name")]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "Enter Last Name")]
    [StringLength(20, MinimumLength = 3, ErrorMessage = "last name must be between 3 and 20 characters.")]
    [Display(Name = "Last Name")]
    public string LastName { get; set; }

    [Required(ErrorMessage = "Enter Email Address")]
    [StringLength(250, MinimumLength = 3, ErrorMessage = "email address must be between 3 and 100 characters.")]
    [Display(Name = "Email Address")]
    public string EmailId { get; set; }

    [Required(ErrorMessage = "Enter Residential Address")]
    [StringLength(250, MinimumLength = 3, ErrorMessage = "residential address must be between 3 and 250 characters.")]
    [Display(Name = "Residential Address")]
    public string EmpAddress { get; set; }

    [Required(ErrorMessage = "Enter City Name")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "city must be between 3 and 50 characters.")]
    [Display(Name = "City Name")]
    public string EmpCity { get; set; }

    [Required(ErrorMessage = "Select Status")]
    [Display(Name = "Status")]
    public bool EmpStatus { get; set; }

    [Required(ErrorMessage = "Enter Qualification")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "qualification must be between 3 and 100 characters.")]
    [Display(Name = "Qualification")]
    public string EmpQualification { get; set; }

    [Required(ErrorMessage = "Please Select Birth Date.")]
    [Display(Name = "Birth Date")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
    public DateTime? BirthDate { get; set; }
    public DateTime? HireDate { get; set; }

    [Required(ErrorMessage = "Please Select Grade.")]
    public string EmpGrade { get; set; }

    [Required(ErrorMessage = "Please enter employee salary"), Range(0, int.MaxValue)]
    [Display(Name = "Salary")]
    public decimal EmpSalary { get; set; }

    // Department: keep a single FK + navigation (convention-based)
    [Required(ErrorMessage = "Please Select Department")]
    [Display(Name = "Department")]
    public int DepartmentId { get; set; }

    public DepartmentMaster? Department { get; set; }

    // Designation: keep a single FK + navigation (convention-based)
    [Required(ErrorMessage = "Please Select Designation")]
    [Display(Name = "Designation")]
    public int DesignationId { get; set; }

    public DesignationMaster? Designation { get; set; }

    public bool? IsDeleted { get; set; }

}
