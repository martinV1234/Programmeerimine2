using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public abstract class BaseRepository<TEntity>(ApplicationDbContext context) : IBaseRepository<TEntity> where TEntity : class
{
    protected DbSet<TEntity> Entities => context.Set<TEntity>();

    public Task<bool> ExistsAsync(int id, CancellationToken ct)
        => Entities.AnyAsync(e => EF.Property<int>(e, "Id") == id, ct);

    public virtual Task<TEntity> GetByIdAsync(int id, CancellationToken ct)
        => Entities.FindAsync(new object[] { id }, ct).AsTask();

    public virtual Task<PagedResult<TEntity>> ListAsync(int page, int pageSize, CancellationToken ct)
        => PageAsync(Entities, page, pageSize, ct);

    protected static Task<PagedResult<TEntity>> PageAsync(IQueryable<TEntity> source, int page, int pageSize, CancellationToken ct)
        => source.AsNoTracking().OrderBy(e => EF.Property<int>(e, "Id")).GetPagedAsync(page, pageSize, ct);

    public void Add(TEntity entity) => Entities.Add(entity);

    public Task<int> DeleteAsync(int id, CancellationToken ct)
        => Entities.Where(e => EF.Property<int>(e, "Id") == id).ExecuteDeleteAsync(ct);
}
