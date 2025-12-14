using Batch33WebApplicatin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Batch33WebApplicatin.Controllers
{
    public class StateManagementController : Controller
    {
        private readonly DotNetBatch33DBContext _context;
        public StateManagementController(DotNetBatch33DBContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            // ViewBag (dynamic, same-request)
            ViewBag.ViewBagMsg = 5000;

            // ViewData (dictionary, same-request)
            ViewData["ViewDataMsg"] = 40000;

            //int num1 = ViewBag.ViewBagMsg;
            //int num2 = (int)ViewData["ViewDataMsg"];

            return View();
        }


        // Step 1: Set TempData and redirect
        public IActionResult SetTempDataMessage()
        {
            //string strViewBagMsg = ViewBag.ViewBagMsg;
            //string strViewDataMsg = ViewData["ViewDataMsg"] as string;
           // string title = ViewData["Title"] as string;

            TempData["Greeting"] = "Hello, This message from TempData";
            return RedirectToAction("PeekTempDataMessage");
        }

        // Step 2: Peek and Keep TempData
        public IActionResult PeekTempDataMessage()
        {
            // Peek reads without removing
            string peeked = TempData.Peek("Greeting") as string; //Post reading data from TempData it will blank/Null in next request

            // Keep ensures it's available for next request
            TempData.Keep("Greeting");

            ViewBag.Message = peeked;
            return View();
        }

        // Step 3: Read and remove TempData
        public IActionResult ReadMessage()
        {
            // This reads and removes the TempData
            string message = TempData["Greeting"] as string;

            ViewBag.Message = message ?? "TempData has expired!";
            return View("PeekTempDataMessage");
        }



        //ActionResult Return type
        public ActionResult<CountryMaster> GetProduct(int id)
        {
            var country = _context.CountryMasters.Find(id);
            if (country == null)
                return NotFound();
            return country;
        }

        //Build- in types Return type
        public string GetMessage()
        {
            return "Hello from ASP.NET Core!";
        }

    }
}
