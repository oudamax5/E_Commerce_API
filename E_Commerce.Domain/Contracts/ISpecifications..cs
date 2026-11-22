

using E_Commerce.Domain.Entities.Coomon;
using System.Linq.Expressions;

namespace E_Commerce.Domain.Contracts
{
    public interface ISpecifications<TEntity, Tkey> where TEntity : BaseEntity<Tkey>
    {
        ICollection<Expression<Func<TEntity, object>>> IncludesExpressions { get; }
        Expression<Func<TEntity, bool>> Criteria { get;}
        Expression<Func<TEntity, object>> OrderBy { get;}
        Expression<Func<TEntity, object>> OrderByDesc { get;}
        public int Take { get;}
        public int Skip { get;}
        public bool Paginated { get;}
    }
}
