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
        private readonly IGenericRepository<Membership> membershipRepo;
        private readonly IAttachmentService attachmentService;
        public MemberService(IMemberRepository memberRepo, 
                             IMapper mapper,
                             IGenericRepository<Membership> membershipRepo,
                             IAttachmentService attachmentService)
        {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
            this.membershipRepo = membershipRepo;
            this.attachmentService = attachmentService;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberVMAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);
            var memberVM = mapper.Map<IEnumerable<MemberViewModel>>(members);
            return memberVM;
        }
        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);

            if(member is null) return null;

            var memberDVM = new MemberDetailsViewModel()
            {
                id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Country} - {member.Address.Street}",
                Photo = member.Photo
            };
            return memberDVM;
        }
        public async Task<bool> AddMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (await memberRepo.AnyAsync(M => M.Email == createMember.Email)) return false;
            if (await memberRepo.AnyAsync(M => M.Phone == createMember.Phone)) return false;

            using var stream = createMember.PhotoFile.OpenReadStream();
            var photo = await attachmentService.UploadAsync(stream, createMember.PhotoFile.FileName, "MemberPhotos", ct: ct);

            var member = mapper.Map<Member>(createMember);
            member.Photo = photo;
            var result = await memberRepo.AddAsync(member, ct) > 0;
            if (result == false)
            {
                attachmentService.Delete(member.Photo, "MemberPhotos");
            }
            return result;
        }
        public async Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct: ct);
            if (member is null) return null;

            var memberVM = mapper.Map<UpdateMemberViewModel>(member);
            return memberVM;
        }
        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMemberVM, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct: ct);
            if (member is null) return false;
            if (await memberRepo.AnyAsync(M => M.Email == updateMemberVM.Email && M.Id != id)) return false; 
            if (await memberRepo.AnyAsync(M => M.Phone == updateMemberVM.Phone && M.Id != id)) return false;

            mapper.Map(updateMemberVM, member);
            return await memberRepo.UpdateAsync(ct) > 0;
        }
        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct: ct);
            if (member is null)  return false;

            var flag = await membershipRepo.AnyAsync(M => M.Id == id && M.EndDate > DateTime.Now, ct);
            if (flag) return false;

            var result = await memberRepo.DeleteAsync(member, ct) > 0;
            if (result && member.Photo is not null)
            {
                attachmentService.Delete(member.Photo, "MemberPhotos");
            }
            
            return result;
        }
        public async Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await memberRepo.GetPhotoAsync(memberId, ct);
        }
    }
}
