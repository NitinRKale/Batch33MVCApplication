using Batch33WebApplicatin.Models;
using Microsoft.AspNetCore.Mvc;

namespace Batch33WebApplicatin.Controllers
{
    public class EmployeeCRUDUsingAPIController : Controller
    {
        private string apiUrl = "https://localhost:7120/api/EmployeeCRUD/";
        private HttpClient httpClient = new HttpClient();

        [HttpGet]
        public IActionResult Index()
        {
            List<EmployeeMaster> employees = new List<EmployeeMaster>();
            HttpResponseMessage response = httpClient.GetAsync(apiUrl).Result;

            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result;
                var empData = Newtonsoft.Json.JsonConvert.DeserializeObject<List<EmployeeMaster>>(result);

                if (empData != null)
                {
                    employees = empData;
                }
            }
            return View(employees);
        }
    }
}
