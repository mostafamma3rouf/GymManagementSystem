using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct = default);
        Task<Trainer?> GetTrainerByIdAsync(int id, CancellationToken ct = default);
    }
}
