using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.Member;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
        }

        private void MemberMapping()
        {
            // <Source, Destination>()  .Configuration
            CreateMap<Member, MemberViewModel>()
                .ForMember(D => D.Gender, Opt => Opt.MapFrom(S => S.Gender.ToString()));   // => (Destination, Options, Source)

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(D => D.Address, Opt => Opt.MapFrom(Src => new Address
                {
                    BuildingNumber = Src.BuildingNumber,
                    Country = Src.City,
                    Street = Src.Street
                }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(D => D.BuildingNumber, Opt => Opt.MapFrom(Src => Src.Address.BuildingNumber))
                .ForMember(D => D.City , Opt => Opt.MapFrom(Src => Src.Address.Country))
                .ForMember(D => D.Street, Opt => Opt.MapFrom(Src => Src.Address.Street));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(D => D.Name, Opt => Opt.Ignore())
                .AfterMap((S, D) =>
                {
                    D.Address.BuildingNumber = S.BuildingNumber;
                    D.Address.Country = S.City;
                    D.Address.Street = S.Street;
                    D.UpdatedAt = DateTime.Now;
                });
        }
    }
}
