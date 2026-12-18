using gymsystem.Repoistiores;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace gymsystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepoistiores _planRepoistiores;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanRepoistiores planRepoistiores, IMembershipRepository membershipRepository)
        {
            _planRepoistiores = planRepoistiores;
            _membershipRepository = membershipRepository;
        }
        public async Task<IActionResult> Index()
        {
            var plans = await _planRepoistiores.GetAllPlansAsync();
            return View(plans);
        }

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
        {
            if (id <= 0)
            {
                return RedirectToAction(nameof(Index));
            }

            var plan = await _planRepoistiores.GetPlanByIdAsync(id, ct);
            if (plan == null)
            {
                return RedirectToAction(nameof(Index));
            }

            if (!plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }

            var hasActiveMembership = await _membershipRepository.AnyAsync(
                m => m.PlanId == id && m.EndDate > DateTime.UtcNow , ct);
            if (hasActiveMembership)
                 return RedirectToAction(nameof(Index));
           



            return View(plan);
        #endregion
        }
    }
}