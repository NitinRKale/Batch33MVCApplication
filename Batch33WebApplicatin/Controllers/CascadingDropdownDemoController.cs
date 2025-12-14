using Batch33WebApplicatin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Batch33WebApplicatin.Controllers
{
    public class CascadingDropdownDemoController : Controller
    {
        private readonly DotNetBatch33DBContext _dbContext;

        public CascadingDropdownDemoController(DotNetBatch33DBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public IActionResult Index()
        {
            ViewBag.Countries = _dbContext.CountryMasters.ToList();
            return View();
        }

        [HttpGet]
        public JsonResult GetStates(int countryId)
        {
            var states = _dbContext.StateMasters
                .Where(s => s.CountryId == countryId)
                .OrderBy(s => s.StateName)
                .Select(s => new { id = s.StateId, name = s.StateName })
                .ToList();

            return Json(states);
        }

        [HttpGet]
        public JsonResult GetCities(int stateId)
        {
            var cities = _dbContext.CityMasters
                .Where(c => c.StateId == stateId)
                .OrderBy(c => c.CityName)
                .Select(c => new { id = c.CityId, name = c.CityName })
                .ToList();

            return Json(cities);
        }

        // Optional POST to receive selected values
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(int? countryId, int? stateId, int? cityId)
        {
            // handle selected values (save, validate, redirect, etc.)
            TempData["SelectedLocation"] = $"{countryId ?? 0}:{stateId ?? 0}:{cityId ?? 0}";
            return RedirectToAction("Index");
        }


    }
}
