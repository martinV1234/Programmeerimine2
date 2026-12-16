using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public sealed class BookingRepository(ApplicationDbContext context) : BaseRepository<Booking>(context), IBookingRepository
{
    public Task<int> CancelUpcomingAsync(int id, int userId, DateTime now, CancellationToken ct)
        => Entities.Where(b => b.Id == id && b.UserId == userId && b.Started > now &&
                !b.IsActive && !b.InvoiceLines.Any()).ExecuteDeleteAsync(ct);

    public Task<bool> HasConflictAsync(int carId, int userId, DateTime start, DateTime end, CancellationToken ct)
        => Entities.AnyAsync(b => (b.CarId == carId || b.UserId == userId) &&
            (b.IsActive || (b.Started < end && b.Finished > start)), ct);

    private IQueryable<Booking> ForUser(int userId)
        => Entities.Include(b => b.Car).Where(b => b.UserId == userId)
            .OrderByDescending(b => b.Started).ThenByDescending(b => b.Id);

    public Task<Booking> GetForUserAsync(int userId, int id, CancellationToken ct)
        => ForUser(userId).SingleOrDefaultAsync(b => b.Id == id, ct);

    public Task<List<Booking>> ListForUserAsync(int userId, CancellationToken ct)
        => ForUser(userId).AsNoTracking().ToListAsync(ct);

    public Task<PagedResult<Booking>> ListForUserAsync(int userId, int page, int pageSize, CancellationToken ct)
        => ForUser(userId).AsNoTracking().GetPagedAsync(page, pageSize, ct);

    public Task<bool> HasNoCarAsync(int id, CancellationToken ct)
        => Entities.AllAsync(e => e.CarId != id, ct);

    public Task<bool> HasNoUserAsync(int id, CancellationToken ct)
        => Entities.AllAsync(e => e.UserId != id, ct);

    private IQueryable<Booking> WithDetails()
        => Entities.Include(b => b.User)
            .Include(b => b.Car).ThenInclude(c => c.CarModel).ThenInclude(m => m.CarManufacturer);

    public override Task<PagedResult<Booking>> ListAsync(int page, int pageSize, CancellationToken ct)
        => PageAsync(WithDetails(), page, pageSize, ct);

    public override Task<Booking> GetByIdAsync(int id, CancellationToken ct)
        => WithDetails()
            .SingleOrDefaultAsync(e => e.Id == id, ct);
}
