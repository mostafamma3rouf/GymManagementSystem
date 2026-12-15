using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Membership;

namespace GymManagementSystem.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository membershipRepo;
        private readonly IMapper mapper;
        private readonly IGenericRepository<Member> memberRepo;
        private readonly IPlanRepository planRepo;
        public MembershipService(IMembershipRepository membershipRepo,
                                 IMapper mapper,
                                 IGenericRepository<Member> memberRepo,
                                 IPlanRepository planRepo)
        {
            this.membershipRepo = membershipRepo;
            this.mapper = mapper;
            this.memberRepo = memberRepo;
            this.planRepo = planRepo;
        }

        public async Task<bool> CancelMembershipAsync(int membershipId, CancellationToken ct = default)
        {
            var membership = await membershipRepo.GetFirstOrDefault(M => M.Id == membershipId, ct);
            if (membership is null) return false;

            if(membership.StartDate > DateTime.Now)
            {
                return await membershipRepo.DeleteAsync(membership, ct) > 0;
            }
            else
            {
                membership.EndDate = DateTime.Now;
                membership.UpdatedAt = DateTime.Now;
                return await membershipRepo.UpdateAsync(ct) > 0;
            }
        }
        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel createMembershipVM, CancellationToken ct = default)
        {
            if (!await memberRepo.AnyAsync(M => M.Id == createMembershipVM.MemberId)) return false;

            var plan = await planRepo.GetByIdAsync(createMembershipVM.PlanId, ct);
            if (plan is null || !plan.IsActive) return false;

            var startDate = createMembershipVM.StartDate ?? DateTime.Now;
            if (startDate.Date < DateTime.Now.Date) return false;

            var latestDate = await membershipRepo.GetLatestEndDateAsync(createMembershipVM.MemberId, DateTime.Now);
            if (latestDate.HasValue && startDate < latestDate.Value)
                startDate = latestDate.Value;

            var membership = new Membership()
            {
                MemberId = createMembershipVM.MemberId,
                PlanId = createMembershipVM.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };

            return await membershipRepo.AddAsync(membership, ct) > 0;
        }
        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct = default)
        {
            var memberships = await membershipRepo.GetMembershipsWithMemberAndPlanAsync(ct: ct);
            var membershipVM = mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
            return membershipVM;
        }
        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDawnAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);
            return mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }
        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDawnAsync(CancellationToken ct = default)
        {
            var plans = await planRepo.GetAllAsync(P => P.IsActive == true, ct);
            return mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }
}
