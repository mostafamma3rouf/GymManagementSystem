using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Member;

namespace GymManagementSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepo;

        public MemberService(IMemberRepository memberRepo, CancellationToken ct = default)
        {
            this.memberRepo = memberRepo;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberVMAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllMembersAsync(ct);

            // Convert Member Entity to MemberViewModel
            var memberVM = members.Select(M => new MemberViewModel()
            {
                id = M.Id,
                Name = M.Name,
                Email = M.Email,
                Phone = M.Phone,
                Photo = M.Photo,
                Gender = M.Gender.ToString(),
            });
            return memberVM;
        }
        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);

            if(member is null) return null;

            // Convert Member Entity to MemberDetailsViewModel
            var memberDVM = new MemberDetailsViewModel()
            {
                id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Country} - {member.Address.Street}",
                Photo = member.Photo,
            };
            return memberDVM;
        }

    }
}
