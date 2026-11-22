
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Coomon;
using E_Commerce.Infrastructure.Data.Contexts;
using E_Commerce.Infrastructure.Specifications;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories;

public class GenericRepository<TEntity, Tkey> : IGenericRepository<TEntity, Tkey> where TEntity :BaseEntity<Tkey>
{
    protected readonly ECommerceDbContext _context;

    public GenericRepository(ECommerceDbContext context)
    {
        _context = context;
    }

    public void Add(TEntity entity)
    {
        _context.Set<TEntity>().Add(entity);
    }

    public async Task<int> CountAsync(ISpecifications<TEntity, Tkey> Spec)
    {
        var Query = SpecificationsEvaluator.CreateQuery(_context.Set<TEntity>(), Spec);
        return await Query.CountAsync();
    }

    public async Task<IReadOnlyList<TEntity>> GetAllAsync()
    {
      return await _context.Set<TEntity>().ToListAsync();
    }

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity, Tkey> Spec)
    {
        var Query = SpecificationsEvaluator.CreateQuery<TEntity, Tkey>(_context.Set<TEntity>(), Spec);
        return await Query.ToListAsync();
    }

    public async Task<TEntity?> GetByIdAsync(Tkey id)
    {
        return await _context.Set<TEntity>().FindAsync(id);
    }

    public async Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, Tkey> Spec)
    {
        var query = SpecificationsEvaluator.CreateQuery(_context.Set<TEntity>(), Spec);
        return await query.FirstOrDefaultAsync();
    }

    public void Remove(TEntity entity)
    {
      _context.Set<TEntity>().Remove(entity);
    }

    public void Update(TEntity entity)
    {
        _context.Set<TEntity>().Update(entity);
    }
}
