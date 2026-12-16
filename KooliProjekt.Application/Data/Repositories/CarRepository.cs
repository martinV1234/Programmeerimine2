using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public sealed class CarRepository(ApplicationDbContext context) : BaseRepository<Car>(context)
{
    public Task<bool> IsRegistrationAvailableAsync(string number, int exceptId, CancellationToken ct)
        => Entities.AllAsync(c => c.Id == exceptId || c.RegistrationNo != number, ct);

    public Task<List<Car>> ListAvailableAsync(DateTime start, DateTime end, CancellationToken ct)
        => WithModel().AsNoTracking()
            .Where(c => !c.Bookings.Any(b => b.IsActive || (b.Started < end && b.Finished > start)))
            .OrderBy(c => c.Id).ToListAsync(ct);

    public Task<bool> HasNoCarModelAsync(int id, CancellationToken ct)
        => Entities.AllAsync(e => e.CarModelId != id, ct);

    private IQueryable<Car> WithModel()
        => Entities.Include(c => c.CarModel).ThenInclude(m => m.CarManufacturer);

    public override Task<PagedResult<Car>> ListAsync(int page, int pageSize, CancellationToken ct)
        => PageAsync(WithModel(), page, pageSize, ct);

    public override Task<Car> GetByIdAsync(int id, CancellationToken ct)
        => WithModel()
            .SingleOrDefaultAsync(e => e.Id == id, ct);
}
