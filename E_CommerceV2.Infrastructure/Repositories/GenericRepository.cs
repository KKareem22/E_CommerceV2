using E_CommerceV2.Domain.Common;
using E_CommerceV2.Domain.Contracts;
using E_CommerceV2.Infrastructure.Data;
using E_CommerceV2.Infrastructure.Specifications;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceV2.Infrastructure.Repositories
{
    internal class GenericRepository<TEntity, TKey>(StoreDbContext dbContext) : IGenericRepository<TEntity, TKey>
        where TEntity : BaseEntity<TKey>
    {
        public void Add(TEntity entity)
        => dbContext.Set<TEntity>().Add(entity);

        public Task<int> CountAsync(ISpecifications<TEntity, TKey> Spec, CancellationToken ct = default)
        {
            return SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), Spec).CountAsync();
        }

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
        => await dbContext.Set<TEntity>().ToListAsync(ct);

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> spec, CancellationToken ct = default)
        {
            var query = SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), spec);
            return await query.ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
        => await dbContext.Set<TEntity>().FindAsync(id, ct);

        public async Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> spec, CancellationToken ct = default)
        {
            var query = SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), spec);
            return await query.FirstOrDefaultAsync(ct);
        }

        public void Remove(TEntity entity)
        => dbContext.Set<TEntity>().Remove(entity);

        public void Update(TEntity entity)
        => dbContext.Set<TEntity>().Update(entity);
    }
}
