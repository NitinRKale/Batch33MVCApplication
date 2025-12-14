using Batch33WebApplicatin.IRepository;
using Batch33WebApplicatin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;

namespace Batch33WebApplicatin.Controllers
{
    public class EmployeeMasterADOController : Controller
    {
        private readonly IEmployeesRepository _employeesRepository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IDesignationRepository _designationRepository;

        public EmployeeMasterADOController(IEmployeesRepository employeesRepository,
                IDepartmentRepository departmentRepository,
                    IDesignationRepository designationRepository)
        {
            _employeesRepository = employeesRepository;
            _departmentRepository = departmentRepository;
            _designationRepository = designationRepository;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = _employeesRepository.GetAllEmployees();

            var employeeList = employees
                .Select(e => new
                {
                    e.EmployeeId,
                    e.FirstName,
                    e.LastName,
                    e.EmailId,
                    //BirthDate = e.BirthDate.HasValue ? e.BirthDate.Value.ToString("yyyy-MM-dd") : "",
                    BirthDate = e.BirthDate.HasValue ? e.BirthDate.Value.ToString("dd-MM-yyyy") : "",
                    e.EmpAddress,
                    e.EmpSalary,
                    EmpStatus = e.EmpStatus ? "Active" : "Inactive",
                    //Department = e.DepartmentMaster != null ? e.DepartmentMaster.DepartmentName : "",
                    // Designation = e.DesignationMaster != null ? e.DesignationMaster.DesignationName : ""
                    Department = e.Department?.DepartmentName != null ? e.Department.DepartmentName : "",
                    Designation = e.Designation?.DesignationName != null ? e.Designation?.DesignationName : ""
                }).ToList();
            return Json(new { data = employeeList });
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Departments = _departmentRepository.GetAllDepartments();
            ViewBag.Designations = _designationRepository.GetAllDesignations();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(EmployeeMaster employee)
        {
            if (employee == null)
            {
                return Json(new { success = false, message = "Invalid request payload. Make sure JSON is sent and property names match the model." });
            }

            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = new List<string>();
                    foreach (var entry in ModelState)
                    {
                        foreach (var err in entry.Value.Errors)
                        {
                            // prefer the explicit error message, fall back to exception message
                            errors.Add(string.IsNullOrWhiteSpace(err.ErrorMessage) ? (err.Exception?.Message ?? "") : err.ErrorMessage);
                        }
                    }

                    return Json(new { success = false, message = "Validation failed.", errors });
                }

                string result = _employeesRepository.CreateEmployee(employee);

                return Json(new
                {
                    success = true,
                    result = "Saved",
                    message = result,
                    ErrorMessage = "",
                    redirectTo = Url.Action("Index", "EmployeeMasterADO")
                });
            }
            catch (Exception ex)
            {
                // Optional: log the exception
                return Json(new { success = false, ErrorMessage = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var employee = _employeesRepository.GetEmployeeById(id);
            if (employee == null)
            {
                return NotFound();
            }
            ViewBag.Departments = _departmentRepository.GetAllDepartments();
            ViewBag.Designations = _designationRepository.GetAllDesignations();
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(EmployeeMaster employee)
        {
            if (employee == null)
            {
                return Json(new { success = false, message = "Invalid request payload. Make sure JSON is sent and property names match the model." });
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = new List<string>();
                    foreach (var entry in ModelState)
                    {
                        foreach (var err in entry.Value.Errors)
                        {
                            // prefer the explicit error message, fall back to exception message
                            errors.Add(string.IsNullOrWhiteSpace(err.ErrorMessage) ? (err.Exception?.Message ?? "") : err.ErrorMessage);
                        }
                    }
                    return Json(new { success = false, message = "Validation failed.", errors });
                }

                string result = _employeesRepository.UpdateEmployee(employee);
                return Json(new
                {
                    success = true,
                    result = "Updated",
                    message = result,
                    ErrorMessage = "",
                    redirectTo = Url.Action("Index", "EmployeeMasterADO")
                });
            }
            catch (Exception ex)
            {
                // Optional: log the exception
                return Json(new { success = false, ErrorMessage = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var employee = _employeesRepository.GetEmployeeById(id);
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var employee = _employeesRepository.GetEmployeeById(id);
            if (employee == null)
            {
                return RedirectToAction("Index");
            }
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int employeeId)
        {
            try
            {
                if(employeeId <= 0)
                {
                    return Json(new { success = false, message = "Invalid Employee Id." });
                }

                string result = _employeesRepository.DeleteEmployee(employeeId);
                return Json(new
                {
                    success = true,
                    result = "Deleted",
                    message = result,
                    ErrorMessage = "",
                    redirectTo = Url.Action("Index", "EmployeeMasterADO")
                });
            }
            catch (Exception ex)
            {
                // Optional: log the exception
                return Json(new { success = false, ErrorMessage = ex.Message });
            }
        }
    }
}
