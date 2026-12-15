using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Membership;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService membershipService;
        public MembershipController(IMembershipService membershipService)
        {
            this.membershipService = membershipService;
        }

        #region Get All Memberships
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var memberships = await membershipService.GetAllMembershipAsync(ct);
            return View(memberships);
        }
        #endregion

        #region Create Memberships
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            ViewBag.Members = new SelectList(await membershipService.GetMembersForDropDawnAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await membershipService.GetPlansForDropDawnAsync(ct), "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMembershipViewModel createMembership, CancellationToken ct = default)
        {
            if(ModelState.IsValid)
            {
                var result = await membershipService.CreateMembershipAsync(createMembership, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Membership Created Successfully";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, "Cannot Create This Membership");
            }

            return View(createMembership);
        }
        #endregion

        #region Cancel Memberships
        [HttpPost]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct = default)
        {
            var result = await membershipService.CancelMembershipAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership Canceled";
            }
            else
            {
                TempData["ErrorMessage"] = "Cannot Canceled This Membership";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
