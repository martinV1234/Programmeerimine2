using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories;

public interface IBookingRepository : IBaseRepository<Booking>
{
    Task<Infrastructure.Paging.PagedResult<Booking>> ListAsync(
        int page, int pageSize, Expression<Func<Booking, bool>> filter, CancellationToken cancellationToken);
    Task<int> CancelUpcomingAsync(int id, int userId, DateTime now, CancellationToken cancellationToken);
}
