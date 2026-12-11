using AutoMapper;
using GymManagementSystem.Entities.Enums;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Member;
using GymManagementSystem.ViewModels.Trainer;

namespace GymManagementSystem.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository trainerRepos;
        private readonly IMapper mapper;
        private readonly IMembershipRepository membershipRepo;

        public TrainerService(ITrainerRepository trainerRepos, 
                              IMapper mapper,
                              IMembershipRepository membershipRepo)
        {
            this.trainerRepos = trainerRepos;
            this.mapper = mapper;
            this.membershipRepo = membershipRepo;
        }
        public async Task<IEnumerable<TrainerViewModel>> GetTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await trainerRepos.GetAllTrainersAsync(ct);
            var trainersVM = trainers.Select(T => new TrainerViewModel
            {
                Id = T.Id,
                Name = T.Name,
                Email = T.Email,
                Phone = T.Phone,
                Address = $"{T.Address.BuildingNumber} - {T.Address.Country} - {T.Address.Street}",
                Specialties = T.Speciality.ToString(),
            });
            return trainersVM;
        }
        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepos.GetTrainerByIdAsync(id, ct);
            if (trainer == null) return null;

            var trainerDVM = new TrainerDetailsViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Address = $"{trainer.Address.BuildingNumber} - {trainer.Address.Country} - {trainer.Address.Street}",
                Specialties = trainer.Speciality.ToString(),
                DateOfBirth = trainer.DateOfBirth.ToString(),
                Gender = trainer.Gender.ToString(),
                HireDate = trainer.CreatedAt.ToString()
            };
            return trainerDVM;
        }
        public async Task<bool> AddAsync(CreateTrainerViewModel createTrainerVM, CancellationToken ct = default)
        {
            if (await trainerRepos.AnyAsync(T => T.Email == createTrainerVM.Email)) return false;
            if (await trainerRepos.AnyAsync(T => T.Phone == createTrainerVM.Phone)) return false;

            // CreateTrainerViewModel => Trainer
            var trainer = mapper.Map<Trainer>(createTrainerVM);
            var result = await trainerRepos.AddTrainerAsync(trainer, ct) > 0;
            return result;
        }
        public async Task<TrainerToUpdateViewModel> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepos.GetFirstOrDefault(T => T.Id == id, ct: ct);
            if (trainer is null)
                return null;
            var trainerVM = mapper.Map<TrainerToUpdateViewModel>(trainer);
            return trainerVM;
        }
        public async Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel updateTrainerVM, CancellationToken ct = default)
        {
            var trainer = await trainerRepos.GetFirstOrDefault(T => T.Id == id, ct: ct);
            if (trainer is null)
                return false;
            if (await trainerRepos.AnyAsync(M => M.Email == updateTrainerVM.Email && M.Id != id))
                return false;
            if (await trainerRepos.AnyAsync(M => M.Phone == updateTrainerVM.Phone && M.Id != id))
                return false;
            mapper.Map(updateTrainerVM, trainer);
            return await trainerRepos.UpdateTrainerAsync(ct) > 0;
        }
        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepos.GetFirstOrDefault(T => T.Id == id, ct: ct);
            if (trainer is null)
                return false;

            var flag = await membershipRepo.AnyAsync(T => T.Id == id);
            if (flag)
                return false;
            return await trainerRepos.DeleteTrainerAsync(trainer, ct) > 0;
        }
    }
}
