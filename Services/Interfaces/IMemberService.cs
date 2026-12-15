using GymManagementSystem.ViewModels.Member;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberVMAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> AddMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default);
        Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMemberVM,CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);
        Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default);
    }
}
