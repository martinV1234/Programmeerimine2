using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public sealed class InvoiceRepository(ApplicationDbContext context) : BaseRepository<Invoice>(context)
{
    private IQueryable<Invoice> ForUser(int userId)
        => Entities.AsNoTracking().Where(i => i.UserId == userId)
            .Include(i => i.InvoiceLines.Where(line => line.Booking.UserId == userId).OrderBy(line => line.Id))
            .OrderByDescending(i => i.InvoiceDate).ThenByDescending(i => i.Id);

    public Task<Invoice> GetForUserAsync(int userId, int id, CancellationToken ct)
        => ForUser(userId).SingleOrDefaultAsync(i => i.Id == id, ct);

    public Task<List<Invoice>> ListForUserAsync(int userId, CancellationToken ct)
        => ForUser(userId).ToListAsync(ct);

    public Task<bool> HasNoUserAsync(int id, CancellationToken ct)
        => Entities.AllAsync(e => e.UserId != id, ct);

    private IQueryable<Invoice> WithUser()
        => Entities.Include(i => i.User);

    public override Task<PagedResult<Invoice>> ListAsync(int page, int pageSize, CancellationToken ct)
        => PageAsync(WithUser(), page, pageSize, ct);

    public override Task<Invoice> GetByIdAsync(int id, CancellationToken ct)
        => WithUser()
            .Include(i => i.InvoiceLines).ThenInclude(l => l.Booking).ThenInclude(b => b.Car)
            .SingleOrDefaultAsync(e => e.Id == id, ct);
}
