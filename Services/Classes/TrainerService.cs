using GymManagementSystem.Entities.Enums;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Trainer;

namespace GymManagementSystem.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository trainerRepos;

        public TrainerService(ITrainerRepository trainerRepos, CancellationToken ct = default)
        {
            this.trainerRepos = trainerRepos;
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
    }
}
