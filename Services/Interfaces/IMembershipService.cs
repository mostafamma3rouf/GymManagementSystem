using GymManagementSystem.ViewModels.Membership;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDawnAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDawnAsync(CancellationToken ct = default);
        Task<bool> CreateMembershipAsync(CreateMembershipViewModel createMembershipVM, CancellationToken ct = default);
        Task<bool> CancelMembershipAsync(int membershipId, CancellationToken ct = default);
    }
}
