using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public sealed class InvoiceLineRepository(ApplicationDbContext context) : BaseRepository<InvoiceLine>(context)
{
    public Task<bool> HasNoBookingAsync(int id, CancellationToken ct)
        => Entities.AllAsync(e => e.BookingId != id, ct);

    public Task<bool> HasNoInvoiceAsync(int id, CancellationToken ct)
        => Entities.AllAsync(e => EF.Property<int?>(e, "InvoiceId") != id, ct);

    private IQueryable<InvoiceLine> WithBooking()
        => Entities.Include(l => l.Booking).ThenInclude(b => b.Car);

    public override Task<PagedResult<InvoiceLine>> ListAsync(int page, int pageSize, CancellationToken ct)
        => PageAsync(WithBooking(), page, pageSize, ct);

    public override Task<InvoiceLine> GetByIdAsync(int id, CancellationToken ct)
        => WithBooking()
            .SingleOrDefaultAsync(e => e.Id == id, ct);
}
