using Batch33WebApplicatin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.NetworkInformation;

namespace Batch33WebApplicatin.Controllers
{
    public class EmployeeModalController : Controller
    {
        private readonly DotNetBatch33DBContext _context;

        public EmployeeModalController(DotNetBatch33DBContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View("IndexCopy");
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees123()
        {
            var employees = await _context.EmployeeMasters.ToListAsync();

            if (employees != null)
            {
                return Json(new { data = employees });
            }
            return Json(new { success = false });
        }

        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _context.EmployeeMasters
                .Include(dep => dep.Department)
                .Include(des => des.Designation)
                .Select(e => new
                {
                    e.EmployeeId,
                    e.FirstName,
                    e.LastName,
                    e.EmailId,
                    e.EmpAddress,
                    e.EmpCity,
                    EmpStatus = e.EmpStatus ? "Active" : "Inactive",
                    e.EmpQualification,
                    //BirthDate = e.BirthDate.HasValue ? e.BirthDate.Value.ToString("yyyy-MM-dd") : "",
                    BirthDate = e.BirthDate.HasValue ? e.BirthDate.Value.ToString("dd-MM-yyyy") : "",
                    HireDate = e.HireDate.HasValue ? e.HireDate.Value.ToString("dd-MM-yyyy") : "",
                    e.EmpGrade,
                    e.EmpSalary,
                    Department = e.Department != null ? e.Department.DepartmentName : "",
                    Designation = e.Designation != null ? e.Designation.DesignationName : ""
                })
                .ToListAsync();

            return Json(new { data = employees });
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeById(int Id)
        {
            var employee = await _context.EmployeeMasters
                .Include(dep => dep.Department)
                .Include(des => des.Designation).Where(d => d.EmployeeId == Id).FirstOrDefaultAsync();
            if (employee != null)
            {
                return Json(new { data = employee });
            }
            return Json(new { success = false });
        }

        [HttpPost]
        public async Task<IActionResult> AddEmployee([FromBody] EmployeeMaster employee)
        {
            if (ModelState.IsValid)
            {
                _context.EmployeeMasters.Add(employee);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateEmployee([FromBody] EmployeeMaster employee)
        {
            var emp = await _context.EmployeeMasters.FindAsync(employee.EmployeeId);
            if (emp == null)
            {
                return Json(new { success = false });
            }
            if (ModelState.IsValid)
            { 
                emp.FirstName = employee.FirstName;
                emp.LastName = employee.LastName;
                emp.EmailId = employee.EmailId;
                emp.EmpAddress = employee.EmpAddress;
                emp.EmpCity = employee.EmpCity;
                emp.EmpStatus = employee.EmpStatus;
                emp.EmpQualification = employee.EmpQualification;
                emp.BirthDate = employee.BirthDate;
                emp.EmpGrade = employee.EmpGrade;
                emp.EmpSalary = employee.EmpSalary;
                emp.DepartmentId = employee.DepartmentId;
                emp.DesignationId = employee.DesignationId;
                
                _context.EmployeeMasters.Update(emp);
                await _context.SaveChangesAsync();

                return Json(new { success = true });
            }
            return Json(new { success = false });
        }
        [HttpPost]
        public async Task<IActionResult> DeleteEmployee(int Id)
        {
            var employee = await _context.EmployeeMasters.FindAsync(Id);
            if (employee == null)
            {
                return Json(new { success = false });
            }
            _context.EmployeeMasters.Remove(employee);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
    }
}
