using gymsystem.Entities;
using gymsystem.Repoistiores;
using gymsystem.Services.Interfaces;
using gymsystem.VuiewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Identity.Client;

namespace gymsystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;
        //private readonly IPlanRepoistiores _planRepoistiores;
        //private readonly IMembershipRepository _membershipRepository;


        public PlanController(IPlanService planService)
        {
            _planService = planService;
            //_planRepoistiores = planRepoistiores;
            //_membershipRepository = membershipRepository;
        }

        // Index 
        public async Task<IActionResult> Index()
        {
            var planViewModels = await _planService.GetAllPlansAsync();
           
            return View(planViewModels);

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

            var planResult =await _planService.GetPlanToUpdateAsync(id, ct);
            if (planResult == null)
            {
                TempData["ErrorMessage"] = "This Plan Can not be Updated";
                return RedirectToAction(nameof(Index));
            }
            
                return View(planResult);


        }

        [HttpPost]
        //[ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit([FromRoute] int id,  UpdatePlanViewModel updatedPlan , CancellationToken ct)
        {
            // Validate Date [Model state ]
            if(!ModelState.IsValid) return View(updatedPlan);

            var updatePlanResult = _planService.UpdatePlanAsync(id, updatedPlan, ct);

            if (await updatePlanResult)
            {
                TempData["SuccessMessage"] = "This Plan Updated";

                return RedirectToAction(nameof(Index));
            }
            else {
                ModelState.AddModelError(string.Empty, "Plan Failed To Update");
                return View (updatePlanResult);
            }                                              
        }


        #endregion

        [HttpPost]
        public async Task<IActionResult> ToggleStatus([FromRoute]int Id,CancellationToken ct)
        {
            var result = await _planService.ToggleStatusAsync(Id , ct);
            if (result)
                TempData["SuccessMessage"] = "Plan Status Changed";
            else
                TempData["ErrorMessage"] = "Failed To Change plan Status";
            return RedirectToAction(nameof(Index));

        }





    }
}
