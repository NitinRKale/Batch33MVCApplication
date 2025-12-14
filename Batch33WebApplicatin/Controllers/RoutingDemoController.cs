using Microsoft.AspNetCore.Mvc;

namespace Batch33WebApplicatin.Controllers
{
    public class RoutingDemoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
