using GymManagementSystem.Contexts;
using GymManagementSystem.Entities.Enums;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymManagementDbContext dbContext;

        public TrainerRepository(GymManagementDbContext dbContext, CancellationToken ct = default)
        {
            this.dbContext = dbContext;
        }

        public async Task<int> AddTrainerAsync(Trainer trainer, CancellationToken ct = default)
        {
            dbContext.Trainers.AddAsync(trainer);
            return await SaveAsync(ct);
        }
        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> expression, CancellationToken ct = default)
        {
            return await dbContext.Trainers.AnyAsync(expression, ct);
        }
        public async Task<int> DeleteTrainerAsync(Trainer trainer, CancellationToken ct = default)
        {
            dbContext.Trainers.Remove(trainer);
            return await SaveAsync(ct);
        }
        public async Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            return await dbContext.Trainers.AsNoTracking().ToListAsync(ct);
        }
        public async Task<Trainer?> GetFirstOrDefault(Expression<Func<Trainer, bool>> expression, CancellationToken ct = default)
        {
            return await dbContext.Trainers.FirstOrDefaultAsync(expression, ct);
        }
        public async Task<Trainer?> GetTrainerByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Trainers.FindAsync(id, ct);
        }
        public async Task<int> UpdateTrainerAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }
        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }

    }
}
