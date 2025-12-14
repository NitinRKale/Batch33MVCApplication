using Batch33WebApplicatin.Models;
using Microsoft.AspNetCore.Mvc;

namespace Batch33WebApplicatin.Controllers
{
    public class DesignationEFController : Controller
    {
        private readonly DotNetBatch33DBContext _context;
        public DesignationEFController(DotNetBatch33DBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var designations = _context.DesignationMasters.Where(d => d.IsDeleted != true).ToList();

            return View(designations);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(DesignationMaster designation)
        {
            if (ModelState.IsValid)
            {
                designation.IsDeleted = false;
                _context.DesignationMasters.Add(designation);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(designation);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            //var designation = _context.DesignationMasters.Find(id);
            //if (designation == null || designation.IsDeleted == true)
            //{
            //    return NotFound();
            //}

            var designation = _context.DesignationMasters
                    .Where(d => d.DesignationId == id && d.IsDeleted != true)
                        .FirstOrDefault();

            if (designation != null)
            {
                return View(designation);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Edit(DesignationMaster designation)
        {
            if (ModelState.IsValid)
            {
                designation.IsDeleted = false;
                _context.DesignationMasters.Update(designation);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(designation);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var designation = _context.DesignationMasters
                    .Where(d => d.DesignationId == id && d.IsDeleted != true)
                        .FirstOrDefault();
            if (designation != null)
            {
                return View(designation);
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var designation = _context.DesignationMasters
                    .Where(d => d.DesignationId == id && d.IsDeleted != true)
                        .FirstOrDefault();
            if (designation != null)
            {
                return View(designation);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var designation = _context.DesignationMasters
                    .Where(d => d.DesignationId == id && d.IsDeleted != true)
                        .FirstOrDefault();
            if (designation != null)
            {
                designation.IsDeleted = true;
                _context.DesignationMasters.Update(designation);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
