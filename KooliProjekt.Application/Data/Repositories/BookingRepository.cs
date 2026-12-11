using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public class BookingRepository : BaseRepository<Booking>, IBookingRepository
{
    public BookingRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    protected override IQueryable<Booking> ListQuery => DbContext.Bookings
        .AsNoTracking()
        .Include(booking => booking.Car)
            .ThenInclude(car => car.CarModel)
            .ThenInclude(model => model.CarManufacturer)
        .Include(booking => booking.User)
        .OrderBy(booking => booking.Id);

    public Task<PagedResult<Booking>> ListAsync(
        int page, int pageSize, Expression<Func<Booking, bool>> filter, CancellationToken cancellationToken)
        => ListQuery.Where(filter).GetPagedAsync(page, pageSize, cancellationToken);

    public Task<int> CancelUpcomingAsync(int id, int userId, DateTime now, CancellationToken cancellationToken)
        => DbContext.Bookings
            .Where(booking => booking.Id == id && booking.UserId == userId &&
                booking.Started > now && !booking.IsActive && !booking.InvoiceLines.Any())
            .ExecuteDeleteAsync(cancellationToken);
}
