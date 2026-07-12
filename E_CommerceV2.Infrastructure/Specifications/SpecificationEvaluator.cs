using E_CommerceV2.Domain.Common;
using E_CommerceV2.Domain.Contracts;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceV2.Infrastructure.Specifications
{
    internal static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> inputQuery, ISpecifications<TEntity, TKey> spec)
            where TEntity : BaseEntity<TKey>
        {
            var query = inputQuery;
            //Conditional filtering based on the specification's criteria
            if (spec.Criteria != null)
            {
                query = query.Where(spec.Criteria);
            }
            //Include related entities based on the specification's include expressions
            if (spec.IncludeExpressions.Any())
            {
                //dbContext.Set<TEntity>().include(Exp)
                query = spec.IncludeExpressions.Aggregate(query, (current, nextExp) => current.Include(nextExp));
            }
            if (spec.OrderBy != null)
            {
                query = query.OrderBy(spec.OrderBy);
            }
            else if (spec.OrderByDescending != null)
            {
                query = query.OrderByDescending(spec.OrderByDescending);
            }

            if (spec.IsPaginated)
            {
                query = query.Skip(spec.Skip).Take(spec.Take);
            }
            return query;
        }
    }
}
