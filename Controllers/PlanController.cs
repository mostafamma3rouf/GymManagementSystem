using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Classes;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService planService;

        public PlanController(IPlanService planService)
        {
            this.planService = planService;
        }

        #region Get All Plans
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            // ViewData[Key] = Value;   => ViewData is a dictionary
            //ViewData["Data"] = "Hello From ViewData";

            // ViewBag.Key = Value;    => ViewBag is a dynamic
            //ViewBag.Data = "Hello From ViewBag";

            // TempData[Key] = Value;    => TempData is a dictionary
            //TempData["Data"] = "Hello From TempData";

            var planVM = await planService.GetAllPlansAsync(ct);
            return View(planVM); // View(Model)
        }

        #endregion

        #region Edit Plans
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var planVM = await planService.GetPlanToUpdateAsync(id, ct);
            if (planVM is null)
            {
                TempData["ErrorMessage"] = "Plan not found or inactive";
                return RedirectToAction(nameof(Index));
            }
            return View(planVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(plan);
            var result = await planService.UpdatePlanAsync(id, plan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan updated successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                // Model State Error => Display Error Message
                ModelState.AddModelError(string.Empty, "Failed to update plan. Please try again.");
                return View(plan);
            }
        }

        #endregion

        #region Active & Deactive Plan
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            var result = await planService.ToggleStatusActivationAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Plan status updated successfully";
            else
                TempData["ErrorMessage"] = "Failed to update plan status. Please try again.";

            return RedirectToAction(nameof(Index));
        }
        #endregion


    }
}
