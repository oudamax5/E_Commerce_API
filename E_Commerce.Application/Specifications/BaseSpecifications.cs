
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Coomon;
using System.Linq.Expressions;

namespace E_Commerce.Application.Specifications
{
    public abstract class BaseSpecifications<TEntity, Tkey> : ISpecifications<TEntity, Tkey> where TEntity : BaseEntity<Tkey>, new()
    {
        public ICollection<Expression<Func<TEntity, object>>> IncludesExpressions { get; } = [];

        public void AddInclude(Expression<Func<TEntity, object>> Include)
        {
            IncludesExpressions.Add(Include);
        }
        public Expression<Func<TEntity, bool>> Criteria {  get; private set; }

        public Expression<Func<TEntity, object>> OrderBy { get; private set; }

        public Expression<Func<TEntity, object>> OrderByDesc { get; private set; }

        public int Take { get; private set; }

        public int Skip { get; private set; }

        public bool Paginated { get; private set; }

        protected BaseSpecifications(Expression<Func<TEntity, bool>> Condition)
        {
            Criteria = Condition;
        }

        protected void AddPagination(int PageSize,int PageIndex)
        {
            Paginated = true;
            Take = PageSize;
            Skip = (PageIndex - 1 ) * PageSize;
        }

        protected void AddOrderBy(Expression<Func<TEntity, object>> OrderByExpression)
        {
            OrderBy= OrderByExpression;
        }
        protected void AddOrderByDesc(Expression<Func<TEntity, object>> OrderByDescExpression)
        {
            OrderByDesc = OrderByDescExpression;
        }

    }
}
