using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Batch33WebApplicatin.Models;

public partial class EmployeeMaster123
{
    [Key]
    public int EmployeeId { get; set; }

    [Required(ErrorMessage ="Enter First Name")]   
    [StringLength(20, MinimumLength = 3, ErrorMessage = "first name must be between 3 and 20 characters.")]
    [Display(Name = "First Name")]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "Enter Last Name")]   
    [StringLength(20, MinimumLength = 3, ErrorMessage = "last name must be between 3 and 20 characters.")]
    [Display(Name = "Lazst Name")]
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
    public DateOnly BirthDate { get; set; }

    public DateOnly? HireDate { get; set; } = null!;

    [Required(ErrorMessage = "Please Select Grade.")]
    public string EmpGrade { get; set; }

    [Required(ErrorMessage = "Please enter employee salary"), Range(0, int.MaxValue)]
    [Display(Name = "Salary")]
    public decimal EmpSalary { get; set; }

    public int DepartmentId { get; set; }

    public int DesignationId { get; set; }

    //public virtual DepartmentMaster? Department { get; set; }

    //public virtual DesignationMaster? Designation { get; set; }
}
