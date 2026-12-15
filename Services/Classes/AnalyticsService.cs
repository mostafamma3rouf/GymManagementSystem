using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.Views.Analytics;

namespace GymManagementSystem.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IMemberRepository memberRepository;
        private readonly IMembershipRepository membershipRepository;
        private readonly ITrainerRepository trainerRepository;
        private readonly ISessionRepository sessionRepository;
        private readonly IPlanRepository planRepository;

        public AnalyticsService(IMemberRepository memberRepository,
                                IMembershipRepository membershipRepository,
                                ITrainerRepository trainerRepository,
                                ISessionRepository sessionRepository,
                                IPlanRepository planRepository)
        {
            this.memberRepository = memberRepository;
            this.membershipRepository = membershipRepository;
            this.trainerRepository = trainerRepository;
            this.sessionRepository = sessionRepository;
            this.planRepository = planRepository;
        }
        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var activePlans = await planRepository.GetAllAsync(P => P.IsActive == true, ct);
            return new AnalyticsViewModel
            {
                TotalMembers = await memberRepository.CountAsync(null, ct),
                TotalTrainers = await trainerRepository.CountAsync(null, ct),
                ActiveMembers = await memberRepository.CountAsync(M => M.MemberSubscriptions.Any(S => S.StartDate <= now && S.EndDate > now )),
                ActivePlans = activePlans.Count(),
                UpcomingSessions = await sessionRepository.CountAsync(S => S.StartDate > now),
                OngoingSessions = await sessionRepository.CountAsync(S => S.StartDate <= now && S.EndDate > now),
                CompletedSessions = await sessionRepository.CountAsync(S => S.EndDate <= now)
            };
        }
    }
}
