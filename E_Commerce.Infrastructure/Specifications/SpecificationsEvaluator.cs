

using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Coomon;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Specifications;

public static class SpecificationsEvaluator
{
    public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> InputQuery, ISpecifications<TEntity, TKey> Spec) where TEntity : BaseEntity<TKey>
    {
        var Query = InputQuery;

        if (Spec != null)
        {
            if(Spec.Criteria != null)
            {
                Query = Query.Where(Spec.Criteria);
            }
            if (Spec.IncludesExpressions.Any())
            {
                
                Query = Spec.IncludesExpressions.Aggregate(Query, (current, nextExp) => current.Include(nextExp));
            }
            if(Spec.OrderBy != null)
            {
                Query = Query.OrderBy(Spec.OrderBy);
            }
            if (Spec.OrderByDesc != null)
            {
                Query = Query.OrderByDescending(Spec.OrderByDesc);
            }
            if (Spec.Paginated)
            {
                Query = Query.Skip(Spec.Skip).Take(Spec.Take);
            }
        }




        return Query;
    }
}
