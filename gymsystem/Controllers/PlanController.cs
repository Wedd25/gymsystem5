using gymsystem.Entities;
using gymsystem.Repoistiores;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Identity.Client;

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
                TempData["ErrorMessage"] = "Plan Can Not Be Edited";
                return RedirectToAction(nameof(Index));
            }

            var plan = await _planRepoistiores.GetPlanByIdAsync(id, ct);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan Can Not Be Edited";

                return RedirectToAction(nameof(Index));
            }

            if (!plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan Can Not Be Edited";

                return RedirectToAction(nameof(Index));
            }

            var hasActiveMembership = await _membershipRepository.AnyAsync(
                m => m.PlanId == id && m.EndDate > DateTime.UtcNow, ct);
            if (hasActiveMembership)
            {
                TempData["ErrorMessage"] = "Plan Can Not Be Edited";

                return RedirectToAction(nameof(Index));

            }

            // ViewBag
            //ViewBag.Message = "Hello From View Bag";


            //View Data
            //ViewData["Message"] = "Hello";

            //TempData


            return View(plan);

        }

        [HttpPost]
        public IActionResult Edit([FromRoute] int id, Plan updatedPlan, CancellationToken ct)
        {
            // Validate Date [Model state ]
            if(!ModelState.IsValid) return View(updatedPlan);

            return View();

        }


        #endregion





    }
}
