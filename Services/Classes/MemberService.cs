using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Member;

namespace GymManagementSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepo;
        private readonly IMapper mapper;
        private readonly IMembershipRepository membershipRepo;

        public MemberService(IMemberRepository memberRepo, 
                             IMapper mapper,
                             IMembershipRepository membershipRepo)
        {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
            this.membershipRepo = membershipRepo;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberVMAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllMembersAsync(ct);
            // Auto Mapper => Convert Member Entity to MemberViewModel
            // <Destination>   (Source)
            var memberVM = mapper.Map<IEnumerable<MemberViewModel>>(members);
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
        public async Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            // Check if Email or Phone already exists in the database or not
            if (await memberRepo.AnyAsync(M => M.Email == createMember.Email)) return false;
            if (await memberRepo.AnyAsync(M => M.Phone == createMember.Phone)) return false;

            // CreateMemberViewModel => Member
            var member = mapper.Map<Member>(createMember);
            var result = await memberRepo.AddAsync(member, ct) > 0;
            return result;
        }
        public async Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct: ct);
            if (member is null)
                return null;
            // Member => UpdateMemberViewModel
            var memberVM = mapper.Map<UpdateMemberViewModel>(member);
            return memberVM;
        }
        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMemberVM, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct: ct);
            if (member is null)
                return false;
            // Check Email, Phone is Unique
            if (await memberRepo.AnyAsync(M => M.Email == updateMemberVM.Email && M.Id != id))
                return false; 
            if (await memberRepo.AnyAsync(M => M.Phone == updateMemberVM.Phone && M.Id != id))
                return false;

            // Update
            // UpdateMemberViewModel => Member
            mapper.Map(updateMemberVM, member);

            // UpdateAsync
            return await memberRepo.UpdateAsync(ct) > 0;
        }
        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct: ct);
            if (member is null) 
                return false;
            // Delete
            // Business Rule: you cannot delete member has active membership
            var flag = await membershipRepo.AnyAsync(M => M.Id == id && M.EndDate > DateTime.Now, ct);
            if (flag)
                return false;
            return await memberRepo.DeleteAsync(member, ct) > 0;
        }
    }
}
