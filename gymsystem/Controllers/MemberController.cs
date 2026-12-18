using gymsystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace gymsystem.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService){
            _memberService = memberService;
        }
        // Get All Members
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMemberAsync(ct);
            return View(members);
        }

        // Get member Details
        public async Task<IActionResult> Details([FromRoute]int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberDtailsAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }
    }
}
 
