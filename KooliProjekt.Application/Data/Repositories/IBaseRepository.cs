using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;

namespace KooliProjekt.Application.Data.Repositories;

public interface IBaseRepository<TEntity> where TEntity : class
{
    Task<bool> ExistsAsync(int id, CancellationToken ct);
    Task<TEntity> GetByIdAsync(int id, CancellationToken ct);
    Task<PagedResult<TEntity>> ListAsync(int page, int pageSize, CancellationToken ct);
    void Add(TEntity entity);
    Task<int> DeleteAsync(int id, CancellationToken ct);
}
