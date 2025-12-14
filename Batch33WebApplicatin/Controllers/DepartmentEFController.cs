using Batch33WebApplicatin.Models;
using Microsoft.AspNetCore.Mvc;

namespace Batch33WebApplicatin.Controllers
{
    public class DepartmentEFController : Controller
    {
        private readonly DotNetBatch33DBContext _context; // runtime entity

        public DepartmentEFController(DotNetBatch33DBContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var departments = _context.DepartmentMasters.Where(d=> d.IsDeleted != true).ToList();

            if (departments != null)
            {
                return View("ShowDepartmentList", departments);
            }
            return NotFound();
        }

        public IActionResult Create()
        {
            return View("Create");
        }

        [HttpPost]
        public IActionResult Create(DepartmentMaster departmentMaster)
        {
            if (ModelState.IsValid)
            {
                departmentMaster.IsDeleted = false;
                _context.DepartmentMasters.Add(departmentMaster);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Create");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var department = _context.DepartmentMasters.Find(id);
            //var dep= _context.DepartmentMasters.Where(d => d.DepartmentId == id).FirstOrDefault();

            if (department != null)
            {
                return View("Edit", department);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Edit(DepartmentMaster departmentMaster)
        {
            if (ModelState.IsValid)
            {
                departmentMaster.IsDeleted = false;
                _context.DepartmentMasters.Update(departmentMaster);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Edit", departmentMaster);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var department = _context.DepartmentMasters.Find(id);
            if (department != null)
            {
                return View("Details", department);
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var department = _context.DepartmentMasters.Find(id);
            if (department != null)
            {
                return View("Delete", department);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DotNetBatch33(int id)
        {
            var department = _context.DepartmentMasters.Find(id);
            if (department != null)
            {
                department.IsDeleted = true;
                _context.DepartmentMasters.Update(department);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
