using GymManagementSystem.Entities.Enums;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct = default);
        Task<Trainer?> GetTrainerByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddTrainerAsync(Trainer trainer,CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Trainer, bool>> expression, CancellationToken ct = default);
        Task<Trainer?> GetFirstOrDefault(Expression<Func<Trainer, bool>> expression, CancellationToken ct = default);
        Task<int> UpdateTrainerAsync(CancellationToken ct = default);
        Task<int> DeleteTrainerAsync(Trainer trainer, CancellationToken ct = default);
    }
}
