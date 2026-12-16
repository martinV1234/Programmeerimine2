using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;

namespace KooliProjekt.Application.Data.Repositories;

public interface IBookingRepository : IBaseRepository<Booking>
{
    Task<int> CancelUpcomingAsync(int id, int userId, DateTime now, CancellationToken ct);
    Task<bool> HasConflictAsync(int carId, int userId, DateTime start, DateTime end, CancellationToken ct);
    Task<Booking> GetForUserAsync(int userId, int id, CancellationToken ct);
    Task<List<Booking>> ListForUserAsync(int userId, CancellationToken ct);
    Task<PagedResult<Booking>> ListForUserAsync(int userId, int page, int pageSize, CancellationToken ct);
    Task<bool> HasNoCarAsync(int id, CancellationToken ct);
    Task<bool> HasNoUserAsync(int id, CancellationToken ct);
}
