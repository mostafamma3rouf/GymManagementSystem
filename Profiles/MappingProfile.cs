using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Entities.Enums;
using GymManagementSystem.ViewModels.Member;
using GymManagementSystem.ViewModels.Membership;
using GymManagementSystem.ViewModels.Session;
using GymManagementSystem.ViewModels.Trainer;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
            TrainerMapper();
            MembershipMapper();
            SessionMapper();
        }

        private void MemberMapping()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(D => D.Gender, Opt => Opt.MapFrom(S => S.Gender.ToString()));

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
        private void TrainerMapper()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(D => D.Address, Opt => Opt.MapFrom(Src => $"{Src.Address.BuildingNumber} - {Src.Address.Country} - {Src.Address.Street}"))
                .ForMember(D => D.Specialties, Opt => Opt.MapFrom(Src => Src.Speciality.ToString()))
                .ForMember(D => D.DateOfBirth, Opt => Opt.MapFrom(Src => Src.DateOfBirth.ToString()))
                .ForMember(D => D.Gender, Opt => Opt.MapFrom(Src => Src.Gender.ToString()))
                .ForMember(D => D.HireDate, Opt => Opt.MapFrom(Src => Src.CreatedAt.ToString()));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(D => D.Address, Opt => Opt.MapFrom(Src => $"{Src.Address.BuildingNumber} - {Src.Address.Country} - {Src.Address.Street}"))
                .ForMember(D => D.Specialties, Opt => Opt.MapFrom(Src => Src.Speciality.ToString()))
                .ForMember(D => D.DateOfBirth, Opt => Opt.MapFrom(Src => Src.DateOfBirth.ToString()))
                .ForMember(D => D.Gender, Opt => Opt.MapFrom(Src => Src.Gender.ToString()))
                .ForMember(D => D.HireDate, Opt => Opt.MapFrom(Src => Src.CreatedAt.ToString()));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(D => D.Address, Opt => Opt.MapFrom(Src => new Address
                {
                    BuildingNumber = Src.BuildingNumber,
                    Country = Src.City,
                    Street = Src.Street
                }));

            CreateMap<Trainer, TrainerToUpdateViewModel>()
                .ForMember(D => D.BuildingNumber, Opt => Opt.MapFrom(Src => Src.Address.BuildingNumber))
                .ForMember(D => D.City, Opt => Opt.MapFrom(Src => Src.Address.Country))
                .ForMember(D => D.Street, Opt => Opt.MapFrom(Src => Src.Address.Street));

            CreateMap<TrainerToUpdateViewModel, Trainer>()
                .ForMember(D => D.Name, Opt => Opt.Ignore())
                .AfterMap((S, D) =>
                {
                    D.Address.BuildingNumber = S.BuildingNumber;
                    D.Address.Country = S.City;
                    D.Address.Street = S.Street;
                    D.UpdatedAt = DateTime.Now;
                });
        }
        private void MembershipMapper()
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(D => D.MemberName, Opt => Opt.MapFrom(Src => Src.Member.Name))
                .ForMember(D => D.PlanName, Opt => Opt.MapFrom(Src => Src.Plan.Name));

            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }
        private void SessionMapper()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(D => D.TrainerName, Opt => Opt.MapFrom(Src => Src.Trainer.Name));

            CreateMap<Session, CreateSessionViewModel>();
            CreateMap<CreateSessionViewModel, Session>();

            CreateMap<Session, UpdateSessionViewModel>();
            CreateMap<UpdateSessionViewModel, Session>()
                .ForMember(D => D.Capacity, Opt => Opt.Ignore());

            CreateMap<Trainer, TrainerSelectViewModel>();

        }
    }
}
