using System;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories;

public interface IBookingRepository : IBaseRepository<Booking>
{
    Task<int> CancelUpcomingAsync(int id, int userId, DateTime now, CancellationToken cancellationToken);
}
