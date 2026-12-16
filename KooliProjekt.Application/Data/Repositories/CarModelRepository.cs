using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public sealed class CarModelRepository(ApplicationDbContext context) : BaseRepository<CarModel>(context)
{
    public Task<bool> IsNameAvailableAsync(string name, int manufacturerId, int exceptId, CancellationToken ct)
        => Entities.AllAsync(m => m.Id == exceptId || m.Name != name || m.CarManufacturerId != manufacturerId, ct);

    public Task<bool> HasNoCarManufacturerAsync(int id, CancellationToken ct)
        => Entities.AllAsync(e => e.CarManufacturerId != id, ct);

    private IQueryable<CarModel> WithManufacturer()
        => Entities.Include(m => m.CarManufacturer);

    public override Task<PagedResult<CarModel>> ListAsync(int page, int pageSize, CancellationToken ct)
        => PageAsync(WithManufacturer(), page, pageSize, ct);

    public override Task<CarModel> GetByIdAsync(int id, CancellationToken ct)
        => WithManufacturer().Include(m => m.Cars)
            .SingleOrDefaultAsync(e => e.Id == id, ct);
}
