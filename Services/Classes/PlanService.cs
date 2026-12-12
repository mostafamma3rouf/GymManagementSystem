using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Plan;

namespace GymManagementSystem.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository planRepo;
        private readonly IMembershipRepository membershipRepo;
        public PlanService(IPlanRepository planRepo, IMembershipRepository membershipRepo, CancellationToken ct = default)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await planRepo.GetAllAsync(null);
            var planVM = plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Price = P.Price,
                Description = P.Description,
                DurationDays = P.DurationDays,
                IsActive = P.IsActive
            });

            return planVM;
        }
        public async Task<EditPlanViewModel> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return null;

            var HasMembership = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMembership) return null;

            EditPlanViewModel planVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                Description = plan.Description
            };

            return planVM;
        }
        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            var planDb = await planRepo.GetByIdAsync(id, ct);
            if (planDb is null || !planDb.IsActive) return false;

            var HasMembership = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMembership) return false;

            planDb.Price = plan.Price;
            planDb.DurationDays = plan.DurationDays;
            planDb.Description = plan.Description;
            planDb.UpdatedAt = DateTime.Now;

            var result = await planRepo.UpdateAsync(ct);
            if (result > 0) return true;
            return false;

        }
        public async Task<bool> ToggleStatusActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan is null) return false;

            var HasMembership = await membershipRepo.AnyAsync(M => M.Id == id && M.EndDate > DateTime.Now, ct);
            if (HasMembership) return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await planRepo.UpdateAsync(ct) > 0;
        }

    }
}
