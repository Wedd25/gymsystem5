using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gymsystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDbContext _dbContext;

        public PlanController(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IActionResult> Index()
        {
            var plan = await _dbContext.Plan.ToListAsync();
            return View(plan);
        }
    }
}
