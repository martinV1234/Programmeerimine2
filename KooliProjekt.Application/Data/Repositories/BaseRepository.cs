using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;

namespace KooliProjekt.Application.Data.Repositories;

public abstract class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
{
    protected BaseRepository(ApplicationDbContext dbContext)
    {
        DbContext = dbContext;
    }

    protected ApplicationDbContext DbContext { get; }
    protected abstract IQueryable<TEntity> ListQuery { get; }

    public async Task<TEntity> GetByIdAsync(int id, CancellationToken cancellationToken)
        => await DbContext.Set<TEntity>().FindAsync(new object[] { id }, cancellationToken);

    public Task<PagedResult<TEntity>> ListAsync(int page, int pageSize, CancellationToken cancellationToken)
        => ListQuery.GetPagedAsync(page, pageSize, cancellationToken);

    public async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken)
    {
        DbContext.Add(entity);
        await DbContext.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public Task UpdateAsync(TEntity entity, CancellationToken cancellationToken)
    {
        DbContext.Update(entity);
        return DbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        if (entity != null)
        {
            DbContext.Remove(entity);
            await DbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
