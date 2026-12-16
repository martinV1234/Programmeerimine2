using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public sealed class CarManufacturerRepository(ApplicationDbContext context) : BaseRepository<CarManufacturer>(context)
{
    public Task<bool> IsNameAvailableAsync(string name, int exceptId, CancellationToken ct)
        => Entities.AllAsync(m => m.Id == exceptId || m.Name != name, ct);

    public override Task<CarManufacturer> GetByIdAsync(int id, CancellationToken ct)
        => Entities.Include(m => m.CarModels)
            .SingleOrDefaultAsync(e => e.Id == id, ct);
}
