
using E_Commerce.Domain.Entities.Coomon;

namespace E_Commerce.Domain.Contracts;

public interface IUnitOfWork
{
    IGenericRepository<TEntity, Tkey> GetRepository<TEntity, Tkey>() where TEntity : BaseEntity<Tkey>;
    Task<int> SaveChangesAsync();
}
