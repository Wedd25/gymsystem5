using gymsystem.Entities;
using Microsoft.AspNetCore.Mvc;

namespace gymsystem.Controllers
{
    public class HomeController1 : Controller
    {
        public IActionResult IndexTest()
        {
            List<Plan> plans = new List<Plan>(){
                new Plan(){Id= 10, Name= "Test01"}
            };
            return View(plans);
        }
    }
}
