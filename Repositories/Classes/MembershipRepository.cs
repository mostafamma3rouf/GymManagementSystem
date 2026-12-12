using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
    {
        private readonly GymManagementDbContext dbContext;
        public MembershipRepository(GymManagementDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime dateTime, CancellationToken ct = default)
        {
            return await dbContext.Memberships.Where(M => M.MemberId == memberId && M.EndDate > dateTime).MaxAsync(M => (DateTime?) M.EndDate, ct);
        }
        public async Task<IEnumerable<Membership>> GetMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? expression = null, CancellationToken ct = default)
        {
            return expression is null ?
                await dbContext.Memberships.Include(M => M.Member).Include(P => P.Plan).ToListAsync(ct)
                :
                await dbContext.Memberships.Include(M => M.Member).Include(P => P.Plan).Where(expression).ToListAsync(ct);
        }
    }
}
