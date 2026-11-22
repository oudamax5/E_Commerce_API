

using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Coomon;
using E_Commerce.Infrastructure.Data.Contexts;

namespace E_Commerce.Infrastructure.Repositories;

public class UnitOfWork(ECommerceDbContext _dbContext) : IUnitOfWork
{
    private readonly Dictionary<string, object> Repo = [];
    public IGenericRepository<TEntity, Tkey> GetRepository<TEntity, Tkey>() where TEntity : BaseEntity<Tkey>
    {
        var Type = typeof(TEntity).Name;
        if(Repo.TryGetValue(Type,out object? value))
            return (IGenericRepository<TEntity, Tkey>)value;

        var NewRepo = new GenericRepository<TEntity, Tkey>(_dbContext);
        Repo[Type] = NewRepo;
        return NewRepo;
    }

    public async Task<int> SaveChangesAsync()
    {
      return await _dbContext.SaveChangesAsync();
    }
}
