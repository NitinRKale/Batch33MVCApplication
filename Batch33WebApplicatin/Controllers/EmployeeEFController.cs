using Microsoft.AspNetCore.Mvc;
using Batch33WebApplicatin.Models;
using Microsoft.EntityFrameworkCore;

namespace Batch33WebApplicatin.Controllers
{
    public class EmployeeEFController : Controller
    {
        //Private dbContext object
        private readonly DotNetBatch33DBContext _context;

        //constructor to initialize the dbContext object
        public EmployeeEFController(DotNetBatch33DBContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var employees = _context.EmployeeMasters
                .Where(e => e.IsDeleted == false)
                .Include(dep => dep.Department)
                .Include(des => des.Designation).ToList();
            return View(employees);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Departments = _context.DepartmentMasters.ToList();
            ViewBag.Designations = _context.DesignationMasters.ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(EmployeeMaster employee)
        {
            ViewBag.Departments = _context.DepartmentMasters.ToList();
            ViewBag.Designations = _context.DesignationMasters.ToList();

            if (ModelState.IsValid)
            {
                employee.EmpStatus = true;
                _context.EmployeeMasters.Add(employee);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(employee);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewBag.Departments = _context.DepartmentMasters.ToList();
            ViewBag.Designations = _context.DesignationMasters.ToList();
            var employee = _context.EmployeeMasters.Where(e => e.EmployeeId == id && e.IsDeleted == false).FirstOrDefault();
            if (employee != null)
            {
                return View(employee);
            }
            return RedirectToAction("Index");

        }

        [HttpPost]
        public IActionResult Edit(EmployeeMaster employee)
        {
            if (ModelState.IsValid)
            {              
                employee.IsDeleted = false;
                _context.EmployeeMasters.Update(employee);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Departments = _context.DepartmentMasters.ToList();
            ViewBag.Designations = _context.DesignationMasters.ToList();
            return View(employee);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var employee = _context.EmployeeMasters.Where(e => e.EmployeeId == id && e.IsDeleted == false)
                .FirstOrDefault();
            if (employee != null)
            {
                return View(employee);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteConfirm(EmployeeMaster employee)
        {
            var emp = _context.EmployeeMasters.Where(e => e.EmployeeId == employee.EmployeeId && e.IsDeleted == false)
                .FirstOrDefault();
            if (emp != null)
            {
                emp.IsDeleted = true;
                _context.EmployeeMasters.Update(emp);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var employee = _context.EmployeeMasters
                .Where(e => e.EmployeeId == id && e.IsDeleted == false)
                .Include(dep => dep.Department)
                .Include(des => des.Designation)
                .FirstOrDefault();
            if (employee != null)
            {
                return View(employee);
            }
            return RedirectToAction("Index");
        }
    }
}
