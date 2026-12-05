using GymManagementSystem.Entities.Enums;
using GymManagementSystem.ViewModels.Trainer;

namespace GymManagementSystem.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetTrainersAsync(CancellationToken ct = default);
        Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default);
    }
}
