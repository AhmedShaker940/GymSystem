using Microsoft.EntityFrameworkCore;
using MVC02.Contexts;
using MVC02.Entities;
using MVC02.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC02.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly GymDbContext dbContext;

        public GenericRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            dbContext.Set<TEntity>().Add(entity);
            return SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().AnyAsync(expression, ct);
        }

       

        public Task<int> DeleteAsync(TEntity member, CancellationToken ct = default)
        {
            dbContext.Set<TEntity>().Remove(member);
            return SaveAsync(ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().FindAsync(id, ct);
        }
        

        public async Task<TEntity?> GetFirstOrDefault(Expression<Func<TEntity, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().FirstOrDefaultAsync(exp, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);

        }

        public async Task<bool> CheckEmailPhoneAsync(Expression<Func<TEntity, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().AnyAsync(exp, ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return 0;
                Console.WriteLine(ex.Message);
            }
        }

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? exp, CancellationToken ct = default)
        {
            return exp is null ? await dbContext.Set<TEntity>().CountAsync(ct)
                : await dbContext.Set<TEntity>().CountAsync(exp, ct);
        }
    }
}
