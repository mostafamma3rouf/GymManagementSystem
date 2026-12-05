using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        // Get Database Connection
        private readonly GymManagementDbContext dbContext;
        // Inject DbContext from the container to the repository
        public MemberRepository(GymManagementDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        // Get All Members
        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
            return await dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        // Get Member by Id
        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Members.FindAsync(id, ct);
        }

    }
}
