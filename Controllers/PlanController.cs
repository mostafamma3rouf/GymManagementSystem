using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Classes;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository planRepo;
        private readonly IMembershipRepository membershipRepo;

        public PlanController(IPlanRepository planRepo, IMembershipRepository membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }

        public async Task<IActionResult> Index()
        {
            var Plans = await planRepo.GetAllAsync();
            var PlanVM = Plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Price = P.Price,
                Description = P.Description,
                DurationDays = P.DurationDays,
                IsActive = P.IsActive
            });
            return View(PlanVM); // View(Model)
        }

        #region Edit Actions
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                // Error Message
                return RedirectToAction(nameof(Index));
            }
            // You cannot update plan aleady has membership active
            // Has Membership or Not
            var HasMembership = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMembership)
            {
                // Error Message
                return RedirectToAction(nameof(Index));
            }

            // Plan => EditPlanViewModel
            EditPlanViewModel PlanVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                Description = plan.Description
            };

            return View(PlanVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            var planDb = await planRepo.GetByIdAsync(id, ct);
            if (planDb is null || !planDb.IsActive)
            {
                // Error Message
                return RedirectToAction(nameof(Index));
            }

            var HasMembership = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMembership)
            {
                // Error Message
                return RedirectToAction(nameof(Index));
            }

            // Ready to update plan
            // Manual Mapping
            // Update Local [Application]
            planDb.Price = plan.Price;
            planDb.DurationDays = plan.DurationDays;
            planDb.Description = plan.Description;
            planDb.UpdatedAt = DateTime.Now;

            // Update Database => SaveChanges() => DbContext
            var result = await planRepo.UpdateAsync(ct);
            if (result > 0)
            {
                // Success Message
                return RedirectToAction(nameof(Index));
            }

            // Model State Error => Display Error Message
            ModelState.AddModelError(string.Empty, "Failed to update plan. Please try again.");
            return View(plan);

        }

        #endregion
    }
}
