using gymsystem.Services.Interfaces;
using gymsystem.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace gymsystem.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        // Get All Members
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMemberAsync(ct);
            return View(members);
        }

        // Get member Details
        public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberDtailsAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }



        #region Create 
        // Get Create 

        public IActionResult Create()
        {
            return View();
        }





        // Post Create
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
        {

            if (!ModelState.IsValid) return View(model);
            // Model State 
            var result = await _memberService.CreateMemberAsync(model, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member Created";
                return RedirectToAction(nameof(Index));

            }
            else
            {
                ModelState.AddModelError(string.Empty, "Email or phone or DateofBirth Invalid");
                return View(model);
            }
            // Service 
            //True => Redirect Action Index 
            // False => View + Invalid Model
        }

        #endregion

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id , CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));

            }
            return View(member);
        }

        // Edit POST
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id , UpdateMemberViewModel model , CancellationToken ct)
        {
            // Model State 
            if (!ModelState.IsValid)
                return View(model);

            // Service 
           var result = await _memberService.UpdateMemberAsync(id, model, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member Updated";
                return View(model);
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed To Update Member");
                return View(model);
            }

        }
        #endregion

        #region Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDtailsAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm([FromRoute]int id , CancellationToken ct)
        {
            // Service 
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            var result = await _memberService.RemoveMemberAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member Deleted";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Cannot Delete this Member ";
                return RedirectToAction(nameof(Index));
            }
        }
        #endregion
    }
}




