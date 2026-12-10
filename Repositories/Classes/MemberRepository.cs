using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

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

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            dbContext.Members.Add(member);
            return await SaveAsync(ct); // SaveChanges
        }
        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> expression, CancellationToken ct = default)
        {
            return await dbContext.Members.AnyAsync(expression, ct);
        }
        public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
            dbContext.Members.Remove(member);
            return await SaveAsync(ct);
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
        public async Task<Member?> GetFirstOrDefault(Expression<Func<Member, bool>> expression, CancellationToken ct = default)
        {
            return await dbContext.Members.FirstOrDefaultAsync(expression, ct);
        }
        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }
        // SaveChanges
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
