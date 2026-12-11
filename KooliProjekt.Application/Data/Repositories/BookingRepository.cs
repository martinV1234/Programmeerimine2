using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories;

public sealed class BookingRepository(ApplicationDbContext dbContext) : BaseRepository<Booking>(dbContext), IBookingRepository
{
    public Task<int> CancelUpcomingAsync(int id, int userId, DateTime now, CancellationToken cancellationToken)
        => DeleteAsync(booking => booking.Id == id && booking.UserId == userId &&
            booking.Started > now && !booking.IsActive && !booking.InvoiceLines.Any(), cancellationToken);
}
