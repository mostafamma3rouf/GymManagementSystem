using AutoMapper;
using AutoMapper.Execution;
using GymManagementSystem.Entities;
using GymManagementSystem.Entities.Enums;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Member;
using GymManagementSystem.ViewModels.Trainer;

namespace GymManagementSystem.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IGenericRepository<Trainer> trainerRepo;
        private readonly IMapper mapper;
        private readonly IGenericRepository<Membership> membershipRepo;

        public TrainerService(IGenericRepository<Trainer> trainerRepo, 
                              IMapper mapper,
                              IGenericRepository<Membership> membershipRepo)
        {
            this.trainerRepo = trainerRepo;
            this.mapper = mapper;
            this.membershipRepo = membershipRepo;
        }
        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await trainerRepo.GetAllAsync(ct);
            var trainersVM = mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
            return trainersVM;
        }
        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetByIdAsync(id, ct);
            if (trainer == null) return null;

            var trainerDVM = mapper.Map<TrainerDetailsViewModel>(trainer);
            return trainerDVM;
        }
        public async Task<bool> AddTrainerAsync(CreateTrainerViewModel createTrainerVM, CancellationToken ct = default)
        {
            if (await trainerRepo.AnyAsync(T => T.Email == createTrainerVM.Email)) return false;
            if (await trainerRepo.AnyAsync(T => T.Phone == createTrainerVM.Phone)) return false;

            var trainer = mapper.Map<Trainer>(createTrainerVM);
            var result = await trainerRepo.AddAsync(trainer, ct) > 0;
            return result;
        }
        public async Task<TrainerToUpdateViewModel> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetFirstOrDefault(T => T.Id == id, ct: ct);
            if (trainer is null) return null;

            var trainerVM = mapper.Map<TrainerToUpdateViewModel>(trainer);
            return trainerVM;
        }
        public async Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel updateTrainerVM, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetFirstOrDefault(T => T.Id == id, ct: ct);
            if (trainer is null) return false;
            if (await trainerRepo.AnyAsync(M => M.Email == updateTrainerVM.Email && M.Id != id)) return false;
            if (await trainerRepo.AnyAsync(M => M.Phone == updateTrainerVM.Phone && M.Id != id)) return false;
            
            mapper.Map(updateTrainerVM, trainer);
            return await trainerRepo.UpdateAsync(ct) > 0;
        }
        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetFirstOrDefault(T => T.Id == id, ct: ct);
            if (trainer is null) return false;

            var flag = await membershipRepo.AnyAsync(T => T.Id == id);
            if (flag) return false;

            return await trainerRepo.DeleteAsync(trainer, ct) > 0;
        }
    }
}
