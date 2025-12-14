using System.Diagnostics;
using Batch33WebApplicatin.Models;
using Microsoft.AspNetCore.Mvc;

namespace Batch33WebApplicatin.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            // ViewBag (dynamic, same-request)
            ViewBag.Message = "Hello from ViewBag";

            // ViewData (dictionary, same-request)
            ViewData["Greeting"] = "Hello from ViewData";

            //TempData Implementation1
            TempData["UserName"] = "Nitin Kale";

            return View();
        }

        [HttpGet]
        public IActionResult Privacy()
        {
            string username;

            if (TempData.ContainsKey("UserName"))
                username = TempData["UserName"].ToString(); // returns "Bill" 

            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        // POST: /Home/Create
        // Sets TempData and redirects to Index to demonstrate TempData persistence across redirect
        [HttpPost]
        public IActionResult Create(string firstName, string lastName)
        {


            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult EmployeeList()
        {
            return View();
        }

        [HttpGet]
        public IActionResult EmployeeDetails(int? empid)
        {
            return View();
        }

 

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
