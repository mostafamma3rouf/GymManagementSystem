using GymManagementSystem.Contexts;
using GymManagementSystem.Entities.Enums;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        private readonly GymManagementDbContext dbContext;
        public TrainerRepository(GymManagementDbContext dbContext, CancellationToken ct = default) : base(dbContext)
        {
            this.dbContext = dbContext;
        }
    }
}
