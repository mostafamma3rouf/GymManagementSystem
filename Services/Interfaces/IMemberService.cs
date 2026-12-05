using GymManagementSystem.ViewModels.Member;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberVMAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default);
        //Task<EditMemberViewModel> GetMemberEditViewModelAsync(int id, CancellationToken ct = default);
    }
}
