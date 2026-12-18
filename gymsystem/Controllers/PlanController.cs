using gymsystem.Repoistiores;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gymsystem.Controllers
{
    public class PlanController : Controller 
    {
        private readonly IPlanRepoistiores _planRepoistiores; 
        public PlanController(IPlanRepoistiores planRepoistiores)
        { 
            _planRepoistiores = planRepoistiores; 
        }
        public async Task<IActionResult> Index() { 
            var plans = await _planRepoistiores.GetAllPlansAsync(); 
             return View(plans);
        } 
    
    }
}
