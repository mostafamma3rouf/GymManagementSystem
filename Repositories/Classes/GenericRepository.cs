using AutoMapper.Execution;
using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly GymManagementDbContext dbContext;

        public GenericRepository(GymManagementDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            dbContext.Set<TEntity>().Add(entity);
            return await SaveAsync(ct);
        }
        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().AnyAsync(expression, ct);
        }
        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? expression, CancellationToken ct = default)
        {
            return expression is null ?
                await dbContext.Set<TEntity>().CountAsync(ct) :
                await dbContext.Set<TEntity>().CountAsync(expression, ct);
        }
        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            dbContext.Set<TEntity>().Remove(entity);
            return await SaveAsync(ct);
        }
        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
        }
        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().FindAsync(id, ct);
        }
        public async Task<TEntity?> GetFirstOrDefault(System.Linq.Expressions.Expression<Func<TEntity, bool>> expression, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().FirstOrDefaultAsync(expression, ct);
        }
        public async Task<int> UpdateAsync(CancellationToken ct = default)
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
