using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public abstract class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
{
    private readonly DbSet<TEntity> _entities;

    protected BaseRepository(ApplicationDbContext dbContext)
    {
        _entities = dbContext.Set<TEntity>();
    }

    public IQueryable<TEntity> Query() => _entities;

    public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken)
        => _entities.AnyAsync(predicate, cancellationToken);

    public Task<bool> AllAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken)
        => _entities.AllAsync(predicate, cancellationToken);

    public virtual Task<TEntity> GetByIdAsync(int id, CancellationToken cancellationToken)
        => _entities.SingleOrDefaultAsync(entity => EF.Property<int>(entity, "Id") == id, cancellationToken);

    public virtual Task<TResult> GetByIdAsync<TResult>(
        int id, Expression<Func<TEntity, TResult>> selector, CancellationToken cancellationToken)
        => _entities.AsNoTracking()
            .Where(entity => EF.Property<int>(entity, "Id") == id)
            .Select(selector)
            .FirstOrDefaultAsync(cancellationToken);

    public virtual Task<PagedResult<TResult>> ListAsync<TResult>(
        int page, int pageSize, Expression<Func<TEntity, TResult>> selector, CancellationToken cancellationToken)
        => _entities.AsNoTracking()
            .OrderBy(entity => EF.Property<int>(entity, "Id"))
            .Select(selector)
            .GetPagedAsync(page, pageSize, cancellationToken);

    public Task<TEntity> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken)
        => _entities.FirstOrDefaultAsync(predicate, cancellationToken);

    public void Add(TEntity entity) => _entities.Add(entity);

    public Task<int> DeleteAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken)
        => _entities.Where(predicate).ExecuteDeleteAsync(cancellationToken);
}
