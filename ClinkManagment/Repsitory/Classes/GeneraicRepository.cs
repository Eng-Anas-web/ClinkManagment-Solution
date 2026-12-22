using ClinkManagment.Context;
using ClinkManagment.Entities;
using ClinkManagment.Repsitory.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinkManagment.Repsitory.Classes
{
    public class GeneraicRepository<TEntity> : IGeneraicRepsitory<TEntity> where TEntity : BaseEntitiy
    {

        protected readonly ClincDbContext _dbContext;
        protected readonly DbSet<TEntity> _set;

        public GeneraicRepository(ClincDbContext dbContext)
        {
            _dbContext = dbContext;
            _set = dbContext.Set<TEntity>();
        }
        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _set.Add(entity);
           return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _set.Remove(entity);
            return await _dbContext.SaveChangesAsync(ct); 
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await _set.AsNoTracking().ToListAsync(ct);
        }

        public async Task<TEntity?> GetById(int id, CancellationToken ct = default)
        {
            return await _set.FindAsync([id], ct); 
        }

        public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            _set.Update(entity);
            return await _dbContext.SaveChangesAsync(ct);
        }
    }
}
