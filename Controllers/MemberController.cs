using GymManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        // Inject MemberService to the controller
        private readonly IMemberService memberService;

        public MemberController(IMemberService memberService)
        {
            this.memberService = memberService;
        }

        #region Get All Members
        // BaseUrl/Member/Index => Get All Members
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var memberVM = await memberService.GetAllMemberVMAsync(ct);
            return View(memberVM);
        }

        #endregion

        #region Get Member Details
        public IActionResult Details(int id, CancellationToken ct = default)
        {
            var memberDetails = memberService.GetMemberDetailsAsync(id, ct).Result;
            if (memberDetails is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(memberDetails);
        }

        #endregion


    }
}
