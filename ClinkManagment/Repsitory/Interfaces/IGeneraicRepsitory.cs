using ClinkManagment.Entities;

namespace ClinkManagment.Repsitory.Interfaces
{
    public interface IGeneraicRepsitory<TEntity> where TEntity : BaseEntitiy
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<TEntity?> GetById(int id, CancellationToken ct = default); 
        Task<int> AddAsync(TEntity entity , CancellationToken ct = default);
        Task<int> UpdateAsync(TEntity entity , CancellationToken ct = default);
        Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default);
    }
}
