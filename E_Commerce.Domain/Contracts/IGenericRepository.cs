
using E_Commerce.Domain.Entities.Coomon;

namespace E_Commerce.Domain.Contracts;

public interface IGenericRepository<TEntity,Tkey> where TEntity : BaseEntity<Tkey> 
{
    void Add(TEntity entity);
    void Update(TEntity entity);
    void Remove(TEntity entity);
    Task<TEntity?> GetByIdAsync(Tkey id);
    Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, Tkey> Spec);
    Task<IReadOnlyList<TEntity>> GetAllAsync();
    Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity,Tkey> Spec);
    Task<int> CountAsync(ISpecifications<TEntity,Tkey> Spec);
}
