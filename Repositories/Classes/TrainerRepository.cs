using GymManagementSystem.Contexts;
using GymManagementSystem.Entities.Enums;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymManagementDbContext dbContext;

        public TrainerRepository(GymManagementDbContext dbContext, CancellationToken ct = default)
        {
            this.dbContext = dbContext;
        }
        public async Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            return await dbContext.Trainers.AsNoTracking().ToListAsync(ct);
        }
        public async Task<Trainer?> GetTrainerByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Trainers.FindAsync(id, ct);
        }
    }
}
