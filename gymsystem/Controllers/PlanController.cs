using gymsystem.Repoistiores;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gymsystem.Controllers
{
    public class PlanController : Controller
    {
        // private readonly GymDbContext _dbContext;
        private readonly IPlanRepoistiores _planRepoistiores = new planRepoistiores();


      
        public async Task<IActionResult> Index()
        {
            var plan = await _planRepoistiores.GetAllPlansAsync();
                return View(plan);
        }
    }
}
