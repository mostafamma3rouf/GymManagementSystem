using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymManagementDbContext dbContext;
        public MemberRepository(GymManagementDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await dbContext.Members.AsNoTracking().Where(M => M.Id == memberId)
                                                         .Select(M => M.Photo)
                                                         .FirstOrDefaultAsync(ct);
        }
    }
}
